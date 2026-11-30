using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n=== Exception Handling ===");
    Console.WriteLine("1 - Workers");
    Console.WriteLine("2 - Calculator");
    Console.WriteLine("0 - Exit");
    Console.Write("Your choice: ");

    try
    {
        int choice = int.Parse(Console.ReadLine()!);
        if (choice == 0) break;
        if (choice == 1) RunWorkerTask();
        else if (choice == 2) RunCalculatorTask();
        else throw new MyExceptionClass("Enter 1, 2, or 0.");
    }
    catch (MyExceptionClass ex) { Console.WriteLine(ex.Message); }
    catch (FormatException ex) { Console.WriteLine("Format error: " + ex.Message); }
}

static void RunWorkerTask()
{
    Worker[] workers = new Worker[3];
    for (int i = 0; i < workers.Length; i++)
    {
        Console.WriteLine($"\nWorker {i + 1}");
        Worker worker = new Worker();
        worker.SurnameAndInitials = ReadText("Surname and initials");
        worker.AgeText = ReadText("Age");
        worker.SalaryText = ReadText("Salary");
        worker.HireDateText = ReadText("Hire date (dd.MM.yyyy)");
        workers[i] = worker;
    }

    Array.Sort(workers, (a, b) => string.Compare(a.SurnameAndInitials, b.SurnameAndInitials, true));
    Console.WriteLine("\nWorkers in alphabetical order:");
    foreach (Worker worker in workers)
        Console.WriteLine($"{worker.SurnameAndInitials}, age: {worker.Age}, salary: {worker.Salary}, hired: {worker.HireDate:dd.MM.yyyy}");

    int years = ReadInteger("\nMinimum experience in full years: ");
    Console.WriteLine("Workers with more than the specified experience:");
    bool found = false;
    foreach (Worker worker in workers)
        if (worker.GetExperienceYears(DateTime.Today) > years)
        {
            Console.WriteLine(worker.SurnameAndInitials);
            found = true;
        }
    if (!found) Console.WriteLine("No workers match this experience.");
}

static string ReadText(string prompt)
{
    Console.Write(prompt + ": ");
    return Console.ReadLine() ?? "";
}

static int ReadInteger(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        try { return int.Parse(Console.ReadLine()!); }
        catch (FormatException ex) { Console.WriteLine("Enter a whole number: " + ex.Message); }
    }
}

static void RunCalculatorTask()
{
    try
    {
        Console.Write("First number: ");
        double first = double.Parse(Console.ReadLine()!, CultureInfo.CurrentCulture);
        Console.Write("Second number: ");
        double second = double.Parse(Console.ReadLine()!, CultureInfo.CurrentCulture);
        Console.Write("Operation (+, -, *, /): ");
        string operation = Console.ReadLine()!;
        Calculator calculator = new Calculator();
        double result = operation switch
        {
            "+" => calculator.Add(first, second),
            "-" => calculator.Sub(first, second),
            "*" => calculator.Mul(first, second),
            "/" => calculator.Div(first, second),
            _ => throw new MyExceptionClass("Unknown operation.")
        };
        Console.WriteLine("Result: " + result);
    }
    catch (DivideByZeroException ex) { Console.WriteLine("Division error: " + ex.Message); }
    catch (FormatException ex) { Console.WriteLine("Format error: " + ex.Message); }
    catch (MyExceptionClass ex) { Console.WriteLine(ex.Message); }
}

class Worker
{
    private string surnameAndInitials = "";
    private int age;
    private decimal salary;
    private DateTime hireDate;

    public string SurnameAndInitials
    {
        get { return surnameAndInitials; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new MyExceptionClass("Surname cannot be empty.");
            surnameAndInitials = value.Trim();
        }
    }
    public string AgeText
    {
        get { return age.ToString(); }
        set
        {
            try { age = int.Parse(value); }
            catch (FormatException ex) { throw new MyExceptionClass("Invalid age format.", ex); }
            if (age <= 0) throw new MyExceptionClass("Age must be greater than zero.");
        }
    }
    public int Age { get { return age; } }
    public string SalaryText
    {
        get { return salary.ToString(); }
        set
        {
            try { salary = decimal.Parse(value, CultureInfo.CurrentCulture); }
            catch (FormatException ex) { throw new MyExceptionClass("Invalid salary format.", ex); }
            if (salary < 0) throw new MyExceptionClass("Salary cannot be negative.");
        }
    }
    public decimal Salary { get { return salary; } }
    public string HireDateText
    {
        get { return hireDate.ToString("dd.MM.yyyy"); }
        set
        {
            try { hireDate = DateTime.ParseExact(value, "dd.MM.yyyy", CultureInfo.InvariantCulture); }
            catch (FormatException ex) { throw new MyExceptionClass("Enter the date in dd.MM.yyyy format.", ex); }
            if (hireDate.Date > DateTime.Today) throw new MyExceptionClass("Hire date cannot be in the future.");
        }
    }
    public DateTime HireDate { get { return hireDate; } }
    public int GetExperienceYears(DateTime today)
    {
        int years = today.Year - hireDate.Year;
        if (hireDate.Date > today.AddYears(-years).Date) years--;
        return years;
    }
}

class Calculator
{
    public double Add(double x, double y) { return x + y; }
    public double Sub(double x, double y) { return x - y; }
    public double Mul(double x, double y) { return x * y; }
    public double Div(double x, double y)
    {
        if (y == 0) throw new DivideByZeroException("The second operand is zero.");
        return x / y;
    }
}

class MyExceptionClass : Exception
{
    public MyExceptionClass(string message) : base(message) { }
    public MyExceptionClass(string message, Exception innerException) : base(message, innerException) { }
}