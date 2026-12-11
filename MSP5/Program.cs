using System;

int size = ReadPositiveInteger("Enter the number of array elements: ");
int[] values = new int[size];

for (int i = 0; i < values.Length; i++)
{
    values[i] = ReadInteger($"Enter element {i + 1}: ");
}

Array numbers = new Array(values);

Console.WriteLine("\n--- IOutput methods ---");
numbers.Show();
numbers.Show("This message is displayed together with the array.");

Console.WriteLine("\n--- IMath methods ---");
Console.WriteLine($"Maximum: {numbers.Max()}");
Console.WriteLine($"Minimum: {numbers.Min()}");
Console.WriteLine($"Average: {numbers.Avg()}");

int valueToSearch = ReadInteger("\nEnter an integer to search for: ");
Console.WriteLine(numbers.Search(valueToSearch)
    ? $"Value {valueToSearch} was found."
    : $"Value {valueToSearch} was not found.");

Console.WriteLine("\n--- ISort methods ---");
numbers.SortAsc();
Console.Write("Ascending order: ");
numbers.Show();

numbers.SortDesc();
Console.Write("Descending order: ");
numbers.Show();

bool isAscending = ReadYesNo("Sort in ascending order? (y/n): ");
numbers.SortByParam(isAscending);
Console.Write(isAscending ? "Sorted by parameter (ascending): " : "Sorted by parameter (descending): ");
numbers.Show();

static int ReadPositiveInteger(string prompt)
{
    while (true)
    {
        int value = ReadInteger(prompt);
        if (value > 0)
        {
            return value;
        }

        Console.WriteLine("The number must be greater than zero.");
    }
}

static int ReadInteger(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
        {
            return value;
        }

        Console.WriteLine("Invalid input. Enter a whole number.");
    }
}

static bool ReadYesNo(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string answer = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
        if (answer == "y" || answer == "yes") return true;
        if (answer == "n" || answer == "no") return false;
        Console.WriteLine("Please enter y or n.");
    }
}

interface IOutput
{
    void Show();
    void Show(string info);
}

interface IMath
{
    int Max();
    int Min();
    float Avg();
    bool Search(int valueToSearch);
}

interface ISort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}

class Array : IOutput, IMath, ISort
{
    private readonly int[] items;

    public Array(int[] values)
    {
        if (values == null || values.Length == 0)
        {
            throw new ArgumentException("The array must contain at least one element.");
        }

        items = (int[])values.Clone();
    }

    public void Show()
    {
        Console.WriteLine(string.Join(", ", items));
    }

    public void Show(string info)
    {
        Console.WriteLine(info);
        Show();
    }

    public int Max()
    {
        int maximum = items[0];
        foreach (int item in items)
        {
            if (item > maximum) maximum = item;
        }

        return maximum;
    }

    public int Min()
    {
        int minimum = items[0];
        foreach (int item in items)
        {
            if (item < minimum) minimum = item;
        }

        return minimum;
    }

    public float Avg()
    {
        long sum = 0;
        foreach (int item in items)
        {
            sum += item;
        }

        return (float)sum / items.Length;
    }

    public bool Search(int valueToSearch)
    {
        foreach (int item in items)
        {
            if (item == valueToSearch) return true;
        }

        return false;
    }

    public void SortAsc()
    {
        Sort(true);
    }

    public void SortDesc()
    {
        Sort(false);
    }

    public void SortByParam(bool isAsc)
    {
        Sort(isAsc);
    }

    private void Sort(bool isAscending)
    {
        for (int i = 0; i < items.Length - 1; i++)
        {
            for (int j = 0; j < items.Length - 1 - i; j++)
            {
                bool shouldSwap = isAscending
                    ? items[j] > items[j + 1]
                    : items[j] < items[j + 1];

                if (shouldSwap)
                {
                    int temporary = items[j];
                    items[j] = items[j + 1];
                    items[j + 1] = temporary;
                }
            }
        }
    }
}
