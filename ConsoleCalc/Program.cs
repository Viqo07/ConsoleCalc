using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
	const decimal TAX_RATE = 0.055m;

	static void Main()
	{
		bool continueRunning = true;
		int totalOperations = 0;
		double lastResult = 0;
		bool hasLastResult = false;

		Dictionary<string, int> operationCounts = new Dictionary<string, int>()
		{
			{ "+", 0 },
			{ "-", 0 },
			{ "*", 0 },
			{ "/", 0 },
			{ "avg", 0 },
			{ "tax", 0 }
		};

		Console.WriteLine("=== Simple Console Calculator ===");

		do
		{
			Console.WriteLine("\nChoose an operation:");
			Console.WriteLine("+  -  *  /  avg  tax  exit");
			Console.Write("Your choice: ");
			string choice = Console.ReadLine()?.ToLower();

			switch (choice)
			{
				case "+":
				case "-":
				case "*":
				case "/":
				case "avg":
					double a = ReadDouble("Enter first number: ");
					double b = ReadDouble("Enter second number: ");

					if (choice == "/" && b == 0)
					{
						Console.WriteLine("⚠ Division by zero is not allowed.");
						break;
					}

					lastResult = choice switch
					{
						"+" => a + b,
						"-" => a - b,
						"*" => a * b,
						"/" => a / b,
						"avg" => (a + b) / 2,
						_ => 0
					};

					Console.WriteLine($"Result: {lastResult:F3}");
					hasLastResult = true;

					operationCounts[choice]++;
					totalOperations++;
					break;

				case "tax":
					decimal amount = ReadDecimal("Enter amount: ");
					decimal tax = amount * TAX_RATE;
					decimal total = amount + tax;

					Console.WriteLine($"Tax: {tax:C}");
					Console.WriteLine($"Total: {total:C}");

					operationCounts["tax"]++;
					totalOperations++;
					hasLastResult = false;
					break;

				case "exit":
					continueRunning = false;
					break;

				default:
					Console.WriteLine("Invalid selection. Try again.");
					break;
			}

		} while (continueRunning);

		// ===== Summary =====
		Console.WriteLine("\n=== Session Summary ===");
		Console.WriteLine($"Total operations performed: {totalOperations}");

		Console.WriteLine("\nOperation counts:");
		foreach (var op in operationCounts)
		{
			Console.WriteLine($"{op.Key}: {op.Value}");
		}

		string lastLine = hasLastResult
			? lastResult.ToString("F3")
			: "N/A";

		Console.WriteLine($"\nLast result was: {lastLine}");
		Console.WriteLine("Goodbye!");
	}

	static double ReadDouble(string prompt)
	{
		double value;
		while (true)
		{
			Console.Write(prompt);
			if (double.TryParse(Console.ReadLine(),
				NumberStyles.Float,
				CultureInfo.InvariantCulture,
				out value))
			{
				return value;
			}
			Console.WriteLine("Invalid number. Please try again.");
		}
	}

	static decimal ReadDecimal(string prompt)
	{
		decimal value;
		while (true)
		{
			Console.Write(prompt);
		}
	}
}