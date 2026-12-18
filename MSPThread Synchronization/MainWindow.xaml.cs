using System.Collections.ObjectModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

namespace MSPThread_Synchronization;

public partial class MainWindow : Window
{
    private static readonly HashSet<char> PunctuationMarks = [
        ',', '.', ';', ':', '—', '–', '-', '…', '!', '?', '"', '\'', '«', '»',
        '(', ')', '{', '}', '[', ']', '<', '>', '/'
    ];

    private readonly ObservableCollection<FileAnalysisResult> _results = [];

    public MainWindow()
    {
        InitializeComponent();
        ResultsGrid.ItemsSource = _results;
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Виберіть папку з текстовими файлами",
            Multiselect = false
        };

        if (dialog.ShowDialog(this) == true)
            FolderPathBox.Text = dialog.FolderName;
    }

    private async void AnalyzeButton_Click(object sender, RoutedEventArgs e)
    {
        string folderPath = FolderPathBox.Text.Trim();
        if (!Directory.Exists(folderPath))
        {
            MessageBox.Show("Вкажіть наявну папку.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string[] files;
        try
        {
            files = Directory.GetFiles(folderPath, "*.txt", SearchOption.TopDirectoryOnly);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не вдалося прочитати папку:\n{ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (files.Length == 0)
        {
            _results.Clear();
            UpdateTotals(0, 0, 0);
            StatusText.Text = "У вибраній папці не знайдено TXT-файлів.";
            return;
        }

        AnalyzeButton.IsEnabled = false;
        _results.Clear();
        UpdateTotals(0, 0, 0);
        StatusText.Text = $"Аналізуються файли: 0 із {files.Length}…";

        try
        {
            AnalysisBatch batch = await Task.Run(() => AnalyzeFiles(files));
            foreach (FileAnalysisResult result in batch.Results.OrderBy(result => result.FileName))
                _results.Add(result);

            UpdateTotals(batch.Totals.Words, batch.Totals.Lines, batch.Totals.Punctuation);
            StatusText.Text = $"Завершено: {batch.CompletedFiles} із {files.Length} файлів.";

            if (batch.Errors.Count > 0)
            {
                string details = string.Join(Environment.NewLine, batch.Errors);
                MessageBox.Show($"Не вдалося проаналізувати деякі файли:{Environment.NewLine}{details}",
                    "Помилки читання", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        finally
        {
            AnalyzeButton.IsEnabled = true;
        }
    }

    private static AnalysisBatch AnalyzeFiles(string[] files)
    {
        var totals = new AnalysisTotals();
        var results = new List<FileAnalysisResult>();
        var errors = new List<string>();
        int completedFiles = 0;
        var threads = new List<Thread>(files.Length);

        foreach (string file in files)
        {
            string capturedFile = file;
            var thread = new Thread(() =>
            {
                try
                {
                    FileAnalysisResult result = AnalyzeFile(capturedFile);
                    totals.Add(result.Words, result.Lines, result.Punctuation);

                    // Monitor гарантує, що кілька потоків безпечно додають результати до спільного списку.
                    bool lockTaken = false;
                    try
                    {
                        Monitor.Enter(results, ref lockTaken);
                        results.Add(result);
                    }
                    finally
                    {
                        if (lockTaken)
                            Monitor.Exit(results);
                    }
                }
                catch (Exception ex)
                {
                    bool lockTaken = false;
                    try
                    {
                        Monitor.Enter(errors, ref lockTaken);
                        errors.Add($"{Path.GetFileName(capturedFile)}: {ex.Message}");
                    }
                    finally
                    {
                        if (lockTaken)
                            Monitor.Exit(errors);
                    }
                }
                finally
                {
                    // Interlocked безпечно оновлює спільний лічильник з будь-якого потоку.
                    Interlocked.Increment(ref completedFiles);
                }
            })
            {
                IsBackground = false,
                Name = $"File analyzer: {Path.GetFileName(file)}"
            };

            threads.Add(thread);
            thread.Start();
        }

        foreach (Thread thread in threads)
            thread.Join();

        return new AnalysisBatch(totals, results, errors, Volatile.Read(ref completedFiles));
    }

    private static FileAnalysisResult AnalyzeFile(string filePath)
    {
        string content = File.ReadAllText(filePath);
        int words = Regex.Matches(content, @"[\p{L}\p{N}]+(?:['’][\p{L}\p{N}]+)*").Count;
        int lines = content.Length == 0
            ? 0
            : content.Count(character => character == '\n') + (content[^1] == '\n' ? 0 : 1);
        int punctuation = content.Count(PunctuationMarks.Contains);

        return new FileAnalysisResult(Path.GetFileName(filePath), words, lines, punctuation, Environment.CurrentManagedThreadId);
    }

    private void UpdateTotals(long words, long lines, long punctuation)
    {
        TotalWordsText.Text = words.ToString("N0");
        TotalLinesText.Text = lines.ToString("N0");
        TotalPunctuationText.Text = punctuation.ToString("N0");
    }

    private sealed class AnalysisTotals
    {
        private readonly object _syncRoot = new();

        public long Words { get; private set; }
        public long Lines { get; private set; }
        public long Punctuation { get; private set; }

        public void Add(long words, long lines, long punctuation)
        {
            bool lockTaken = false;
            try
            {
                Monitor.Enter(_syncRoot, ref lockTaken);
                Words += words;
                Lines += lines;
                Punctuation += punctuation;
            }
            finally
            {
                if (lockTaken)
                    Monitor.Exit(_syncRoot);
            }
        }
    }

    private sealed record FileAnalysisResult(string FileName, int Words, int Lines, int Punctuation, int ThreadId);
    private sealed record AnalysisBatch(AnalysisTotals Totals, List<FileAnalysisResult> Results, List<string> Errors, int CompletedFiles);
}
