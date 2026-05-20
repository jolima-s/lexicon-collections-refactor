namespace LexiconCollectionsRefactor.Helpers
{
    public static class ConsoleHelper
    {
        // Displays content with a divider at top and bottom
        public static void DisplayWithDivider(string[] lines, char divider = '-')
        {
            int longestLine = 35;

            foreach (string line in lines)
                longestLine = Math.Max(longestLine, line.Length);

            string dividerString = new string(divider, longestLine);
            Console.WriteLine($"{dividerString}\n");
            foreach (string line in lines)
            {
                int lineLength = line.Length;
                Console.WriteLine(line.PadLeft((longestLine + lineLength) / 2));
            }
            Console.WriteLine($"\n{dividerString}");
        }

        public enum Directions
        {
            row,
            column
        }

        // Displays a selection of options, that the user can toggle between using the keyboard. Returns the value of the selected field when the user presses Enter
        public static T KeyboardConsoleSelection<T>(string title, List<(string label, T value)> options, Directions direction = Directions.row)
        {
            if (options == null || options.Count == 0)
                throw new ArgumentException("Options cannot be empty.");

            bool userSelected = false;
            int activeIdx = 0;

            InsertSpace();
            Console.WriteLine(title);
            Console.CursorVisible = false;

            do
            {
                foreach (var option in options)
                {
                    if (options[activeIdx].label == option.label)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                        Console.ResetColor();

                    if (direction == Directions.row)
                        Console.Write(option.label);
                    else
                        Console.WriteLine(option.label);
                }
                Console.ResetColor();


                ConsoleKey[] forwardKeys = [ConsoleKey.RightArrow, ConsoleKey.DownArrow, ConsoleKey.D, ConsoleKey.S, ConsoleKey.Tab];
                ConsoleKey[] backwardKeys = [ConsoleKey.LeftArrow, ConsoleKey.UpArrow, ConsoleKey.A, ConsoleKey.W];

                ConsoleKey userKeyPressed = Console.ReadKey(true).Key;
                if (userKeyPressed == ConsoleKey.Enter)
                    userSelected = true;
                else
                {
                    if (backwardKeys.Contains(userKeyPressed))
                    {
                        activeIdx = activeIdx - 1 < 0 ? options.Count - 1 : activeIdx - 1;
                    }
                    else if (forwardKeys.Contains(userKeyPressed))
                    {
                        activeIdx = (activeIdx + 1) % options.Count;
                    }

                    // Reset the cursor, move it at the top of the options, so next time it will write over the old one
                    Console.SetCursorPosition(0, Console.CursorTop - (direction == Directions.row ? 0 : options.Count));
                }

            } while (!userSelected);

            InsertSpace();
            Console.CursorVisible = true;
            return options[activeIdx].value;

        }

        public static bool YesNoUserSelection(string question)
        {
            return KeyboardConsoleSelection(question, [(label: " YES ", value: true), (label: " NO ", value: false)]);
        }

        public static void GoBack()
        {
            if (KeyboardConsoleSelection("", [(label: " Go back ", value: true)]))
                Console.Clear();
        }

        public static string GetUserInput(string prompt)
        {
            Console.Write($"{prompt} ");
            return Console.ReadLine() ?? string.Empty;
        }

        public static void Message(string message, MessageType messageType)
        {
            switch (messageType)
            {
                case MessageType.Error:
                    Console.BackgroundColor = ConsoleColor.Red;
                    break;
                case MessageType.Success:
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
            }

            Console.ForegroundColor = ConsoleColor.Black;
            InsertSpace();
            Console.WriteLine(message);
            InsertSpace();
            Console.ResetColor();
        }

        public enum MessageType
        {
            Error,
            Success
        }

        public static void InsertSpace() => Console.WriteLine();
    }
}
