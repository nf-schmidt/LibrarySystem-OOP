var b1 = new Book() { Title = "The Great Gatsby", Year = 1925, PageCount = 180 };
var b2 = new AudioBook() { Title = "Becoming", Year = 2018, DurationMinutes = 1140 };

// Should print: Count: 2
Console.WriteLine($"Total Library Items: {LibraryItem.TotalItems}");

var b3 = new Book() { Title = "C# 12 in a Nutshell", Year = 2023, PageCount = 1000 };

// Should print: Count: 3
Console.WriteLine($"Total Library Items: {LibraryItem.TotalItems}");

// Testing IDs and Late Fees
// IDs should start at 5000
Console.WriteLine($"{b1.ID}: {b1.Title} (Late Fee: ${b1.CalculateLateFee(3)})"); // Expected: $0.75
Console.WriteLine($"{b2.ID}: {b2.Title} (Late Fee: ${b2.CalculateLateFee(3)})"); // Expected: $3.00
Console.WriteLine($"{b3.ID}: {b3.Title} (Late Fee: ${b3.CalculateLateFee(3)})"); // Expected: $0.75
