namespace FileAnalyzer.ConsoleApp.UI
{
    public static class ConsoleInput
    {
        public static int ReadChoice(int maxOption)
        {
            while (true)
            {
                Console.Write("Your choice: ");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    return 0;
                }

                if (int.TryParse(input.Trim(), out int choice) && choice >= 0 && choice <= maxOption)
                {
                    return choice;
                }

                Console.WriteLine($"Invalid input. Please enter a number between 0 and {maxOption}.");
            }
        }

        public static void WaitForKeyToExit()
        {
            if (Console.IsInputRedirected)
            {
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(intercept: true);
        }

        public static bool Confirm(string question)
        {
            while (true)
            {
                Console.Write($"{question} (y/n): ");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    return false;
                }

                switch (input.Trim().ToLowerInvariant())
                {
                    case "y":
                    case "yes":
                        return true;
                    case "n":
                    case "no":
                        return false;
                }

                Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
            }
        }
    }
}