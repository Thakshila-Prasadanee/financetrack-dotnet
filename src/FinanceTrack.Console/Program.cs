Console.WriteLine("==============================");
Console.WriteLine("        FINANCETRACK          ");
Console.WriteLine("==============================");

Console.WriteLine("Welcome to FinanceTrack!");

Console.WriteLine("1. Add Income");
Console.WriteLine("2. Add Expense");
Console.WriteLine("3. View Transactions");
Console.WriteLine("4. View Balance");
Console.WriteLine("5. Exit");

Console.Write("Select an option: ");

string? option = Console.ReadLine();

Console.WriteLine($"You selected: {option}");