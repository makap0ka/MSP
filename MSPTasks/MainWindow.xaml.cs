using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;

namespace MSPTasks;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<TimeResult> _timeResults = [];

    public MainWindow()
    {
        InitializeComponent();
        TimeResultsGrid.ItemsSource = _timeResults;
    }

    private void StartTaskButton_Click(object sender, RoutedEventArgs e)
    {
        var task = new Task<DateTime>(() => DateTime.Now);
        task.Start();
        task.Wait();
        AddTimeResult("Task.Start()", task.Result);
    }

    private void FactoryTaskButton_Click(object sender, RoutedEventArgs e)
    {
        Task<DateTime> task = Task.Factory.StartNew(() => DateTime.Now);
        task.Wait();
        AddTimeResult("Task.Factory.StartNew()", task.Result);
    }

    private void RunTaskButton_Click(object sender, RoutedEventArgs e)
    {
        Task<DateTime> task = Task.Run(() => DateTime.Now);
        task.Wait();
        AddTimeResult("Task.Run()", task.Result);
    }

    private void AddTimeResult(string method, DateTime value)
    {
        _timeResults.Insert(0, new TimeResult(method, value.ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.CurrentCulture)));
    }

    private void PrimesButton_Click(object sender, RoutedEventArgs e)
    {
        Task<int[]> task = Task.Run(() => GeneratePrimes(0, 1000));
        task.Wait();
        PrimesOutput.Text = string.Join(", ", task.Result);
    }

    private void BoundedPrimesButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(PrimeStartBox.Text, out int start) || !int.TryParse(PrimeEndBox.Text, out int end))
        {
            ShowInputError("Введіть цілі числа для обох меж.");
            return;
        }

        if (start > end)
        {
            ShowInputError("Початкова межа має бути меншою або дорівнювати кінцевій.");
            return;
        }

        Task<int[]> task = Task.Run(() => GeneratePrimes(start, end));
        task.Wait();
        int[] primes = task.Result;
        BoundedPrimesOutput.Text = $"Прості числа в діапазоні [{start}; {end}]:\n{string.Join(", ", primes)}\n\nКількість: {primes.Length}";
    }

    private void StatisticsButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryParseArray(StatisticsArrayBox.Text, out int[] values, out string error))
        {
            ShowInputError(error);
            return;
        }

        var results = new object[4];
        Task[] tasks =
        [
            Task.Run(() => results[0] = values.Min()),
            Task.Run(() => results[1] = values.Max()),
            Task.Run(() => results[2] = values.Average()),
            Task.Run(() => results[3] = values.Sum(value => (long)value))
        ];

        Task.WaitAll(tasks);
        StatisticsOutput.Text = $"Масив: {string.Join(", ", values)}\n\n" +
                                $"Мінімум: {results[0]}\n" +
                                $"Максимум: {results[1]}\n" +
                                $"Середнє арифметичне: {Convert.ToDouble(results[2], CultureInfo.InvariantCulture):0.##}\n" +
                                $"Сума: {results[3]}";
    }

    private void ContinuationButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryParseArray(ContinuationArrayBox.Text, out int[] values, out string error))
        {
            ShowInputError(error);
            return;
        }

        if (!int.TryParse(SearchValueBox.Text, out int searchValue))
        {
            ShowInputError("Введіть ціле число для бінарного пошуку.");
            return;
        }

        Task<int[]> distinctTask = Task.Run(() => values.Distinct().ToArray());
        Task<int[]> sortTask = distinctTask.ContinueWith(previous => previous.Result.OrderBy(value => value).ToArray());
        Task<string> searchTask = sortTask.ContinueWith(previous =>
        {
            int[] sorted = previous.Result;
            int index = Array.BinarySearch(sorted, searchValue);
            return index >= 0
                ? $"Значення {searchValue} знайдено на позиції {index} (нумерація з 0)."
                : $"Значення {searchValue} не знайдено.";
        });

        searchTask.Wait();
        int[] uniqueValues = distinctTask.Result;
        int[] sortedValues = sortTask.Result;
        ContinuationOutput.Text = $"Початковий масив: {string.Join(", ", values)}\n" +
                                  $"Без дублікатів: {string.Join(", ", uniqueValues)}\n" +
                                  $"Після сортування: {string.Join(", ", sortedValues)}\n" +
                                  searchTask.Result;
    }

    private static int[] GeneratePrimes(int start, int end)
    {
        var primes = new List<int>();
        for (int number = Math.Max(start, 2); number <= end; number++)
        {
            bool isPrime = true;
            for (int divisor = 2; divisor <= number / divisor; divisor++)
            {
                if (number % divisor != 0)
                    continue;

                isPrime = false;
                break;
            }

            if (isPrime)
                primes.Add(number);
        }

        return primes.ToArray();
    }

    private static bool TryParseArray(string text, out int[] values, out string error)
    {
        string[] parts = text.Split([',', ';', ' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var parsed = new List<int>(parts.Length);
        foreach (string part in parts)
        {
            if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) &&
                !int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                values = [];
                error = $"Не вдалося прочитати «{part}» як ціле число.";
                return false;
            }

            parsed.Add(value);
        }

        if (parsed.Count == 0)
        {
            values = [];
            error = "Введіть хоча б одне ціле число.";
            return false;
        }

        values = parsed.ToArray();
        error = string.Empty;
        return true;
    }

    private void ShowInputError(string message)
    {
        MessageBox.Show(message, "Перевірте введені дані", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private sealed record TimeResult(string Method, string Value);
}
