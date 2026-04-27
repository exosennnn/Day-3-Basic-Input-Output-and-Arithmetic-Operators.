using System;

Console.WriteLine("=== SIMPLE INTEREST CAULCULATOR ===");

Console.Write("Enter Your Name: ");
string name = Console.ReadLine();

Console.Write("Enter Amount To Borrow (Principal): ");
double principal = double.Parse(Console.ReadLine());

Console.Write("Enter Interest Rate (in %): ");
double rate = double.Parse(Console.ReadLine());

Console.Write("Enter Time (in years): ");
int time = int.Parse(Console.ReadLine());

double interest = (principal * rate * time) / 100;
double totalAmount = principal + interest;

Console.WriteLine("\n--- LOAN SUMMARY ---");
Console.WriteLine($"Client Name: {name}");
Console.WriteLine($"Interest Earned: {interest:C}"); // :C formats it as Currency
Console.WriteLine($"Total to Pay: {totalAmount:C}");