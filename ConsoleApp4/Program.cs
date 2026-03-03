using System;

class Program
{
	static void Main(string[] args)
	{
		Console.Write("Enter a number: ");
		string number = Console.ReadLine();

		if (string.IsNullOrWhiteSpace(number))
		{
			Console.WriteLine("Invalid input.");
			return;
		}

		// Remove negative sign if meron
		if (number.StartsWith("-"))
		{
			number = number.Substring(1);
		}

		int count = number.Length;

		Console.WriteLine("Number of digits: " + count);
	}
}