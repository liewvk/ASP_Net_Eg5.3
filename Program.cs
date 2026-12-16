List<decimal> sales = new()
{
    120m, 85.50m, 200m, 94.50m
};
sales.Add(50m);
decimal total = 0m;

foreach (decimal sale in sales)
{
    total += sale;
    Console.WriteLine($"${sale:F2}");
}

Console.WriteLine($"Total: ${total:F2}");
Console.WriteLine($"Records: {sales.Count}");
Console.WriteLine(
    $"Average: ${total / sales.Count:F2}");

