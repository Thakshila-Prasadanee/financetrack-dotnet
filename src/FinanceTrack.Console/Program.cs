// ==========================================
// Task 01 - Application Constants
// ==========================================

const string AppName = "FinanceTrack";
const string AppVersion = "v0.1.0";
const string Currency = "LKR";
const int MonthsPerYear = 12;

// ==========================================
// Day 01 - Welcome Screen
// ==========================================

Console.WriteLine("====================================");
Console.WriteLine($"          {AppName.ToUpper()}");
Console.WriteLine($"              {AppVersion}");
Console.WriteLine("====================================");

Console.Write("Enter your name: ");
string? userName = Console.ReadLine();

Console.WriteLine($"Welcome, {userName}!");
Console.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd}");

Console.WriteLine();

Console.WriteLine("1. Add Income");
Console.WriteLine("2. Add Expense");
Console.WriteLine("3. View Transactions");
Console.WriteLine("4. View Balance");
Console.WriteLine("5. Exit");

Console.Write("Select an option: ");
string? option = Console.ReadLine();

Console.WriteLine($"You selected: {option}");

Console.WriteLine();

// ==========================================
// Task 02 - Read User Input
// ==========================================

Console.Write("Enter monthly income: ");
string? incomeInput = Console.ReadLine();

bool isIncomeValid = decimal.TryParse(
    incomeInput,
    out decimal monthlyIncome
);

// ==========================================
// Task 03 - Validate Income
// ==========================================

if (!isIncomeValid || monthlyIncome < 0)
{
    Console.WriteLine("Invalid income.");
    return;
}

// Read monthly expenses

Console.Write("Enter monthly expenses: ");
string? expenseInput = Console.ReadLine();

bool isExpenseValid = decimal.TryParse(
    expenseInput,
    out decimal monthlyExpenses
);

// Validate expenses

if (!isExpenseValid || monthlyExpenses < 0)
{
    Console.WriteLine("Invalid expenses.");
    return;
}

// ==========================================
// Task 04 - Calculate Balance
// ==========================================

decimal balance = monthlyIncome - monthlyExpenses;

// ==========================================
// Task 05 - Calculate Percentages
// ==========================================

decimal? savingsPercentage = null;
decimal? expensePercentage = null;

if (monthlyIncome > 0)
{
    savingsPercentage = (balance / monthlyIncome) * 100m;

    expensePercentage = (monthlyExpenses / monthlyIncome) * 100m;
}

// ==========================================
// Calculate Annual Estimates
// ==========================================

decimal annualIncome = monthlyIncome * MonthsPerYear;
decimal annualSavings = balance * MonthsPerYear;

// ==========================================
// Task 06 - Display Financial Summary
// ==========================================

Console.WriteLine();

Console.WriteLine("====================================");
Console.WriteLine("     MONTHLY FINANCIAL SUMMARY");
Console.WriteLine("====================================");

Console.WriteLine($"Income:   {Currency} {monthlyIncome:N2}");
Console.WriteLine($"Expenses: {Currency} {monthlyExpenses:N2}");
Console.WriteLine($"Balance:  {Currency} {balance:N2}");

// Display percentages

if (monthlyIncome > 0)
{
    Console.WriteLine($"Savings Percentage: {savingsPercentage:F2}%");
    Console.WriteLine($"Expense Percentage: {expensePercentage:F2}%");
}
else
{
    Console.WriteLine("Savings Percentage: N/A");
    Console.WriteLine("Expense Percentage: N/A");
}

Console.WriteLine();

// Display annual estimates

Console.WriteLine($"Estimated Annual Income:  {Currency} {annualIncome:N2}");
Console.WriteLine($"Estimated Annual Savings: {Currency} {annualSavings:N2}");

Console.WriteLine("====================================");
