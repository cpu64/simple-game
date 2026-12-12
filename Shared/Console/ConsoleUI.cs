using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public sealed class ConsoleUI
{
    private readonly List<string> _messages = new();
    private readonly StringBuilder _input = new();
    private readonly object _lock = new();

    private readonly CommandFactory _commandFactory;
    private readonly Stack<Command> _commandHistory = new();

    private readonly List<string> _inputHistory = new();
    private int _historyIndex = -1;
    private string _savedInput = "";

    public ConsoleUI(CommandFactory commandFactory)
    {
        _commandFactory = commandFactory;
    }

    public void WriteLine(string message)
    {
        lock (_lock)
        {
            _messages.AddRange(message.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None));

            Redraw();
        }
    }

    public void Run()
    {
        lock (_lock)
        {
            Console.CursorVisible = false;
            Redraw();
        }

        try
        {
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Escape)
                    break;

                string? command = null;

                lock (_lock)
                {
                    if (key.Key == ConsoleKey.Enter)
                    {
                        command = _input.ToString();

                        if (!string.IsNullOrWhiteSpace(command))
                        {
                            _inputHistory.Add(command);
                        }

                        _input.Clear();
                        _historyIndex = -1;
                        _savedInput = "";
                    }
                    else if (key.Key == ConsoleKey.UpArrow)
                    {
                        NavigateHistory(-1);
                    }
                    else if (key.Key == ConsoleKey.DownArrow)
                    {
                        NavigateHistory(1);
                    }
                    else if (key.Key == ConsoleKey.Backspace)
                    {
                        if (_input.Length > 0)
                            _input.Length--;

                        _historyIndex = -1;
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        _input.Append(key.KeyChar);
                        _historyIndex = -1;
                    }

                    Redraw();
                }

                // Execute outside the lock because commands may call WriteLine().
                if (command != null)
                    ExecuteCommand(command);
            }
        }
        finally
        {
            lock (_lock)
            {
                Console.CursorVisible = true;
            }
        }
    }

    private void NavigateHistory(int direction)
    {
        if (_inputHistory.Count == 0)
            return;

        if (direction < 0)
        {
            // First navigation: save the current input.
            if (_historyIndex == -1)
            {
                _savedInput = _input.ToString();
                _historyIndex = _inputHistory.Count;
            }

            if (_historyIndex > 0)
                _historyIndex--;
        }
        else
        {
            if (_historyIndex == -1)
                return;

            _historyIndex++;

            if (_historyIndex >= _inputHistory.Count)
            {
                // Restore the input that existed before navigation.
                _historyIndex = -1;
                _input.Clear();
                _input.Append(_savedInput);
                return;
            }
        }

        _input.Clear();
        _input.Append(_inputHistory[_historyIndex]);
    }

    private void ExecuteCommand(string input)
    {
        string command = input.Trim();

        switch (command.ToLowerInvariant())
        {
            case "help":
                WriteLine("Available commands:");
                WriteLine("  help             - Show available commands");
                WriteLine("  undo             - Undo the last command");
                WriteLine("  clear            - Clear the console");
                WriteLine(_commandFactory.GetHelp());
                return;

            case "clear":
                lock (_lock)
                {
                    _messages.Clear();
                    Redraw();
                }
                return;

            case "undo":
                if (_commandHistory.TryPop(out Command? previousCommand))
                {
                    CommandResult res = previousCommand.Undo();

                    WriteLine(res.Message);

                    if (!res.Success)
                        _commandHistory.Push(previousCommand);
                }
                else
                {
                    WriteLine("Nothing to undo.");
                }
                return;
        }

        CommandHandlerResult result = _commandFactory.Create(command);

        if (result.Error != null)
        {
            WriteLine(result.Error);
            return;
        }

        if (result.Command == null)
        {
            WriteLine($"Unknown command: {command}");
            return;
        }

        CommandResult executionResult = result.Command.Execute();

        WriteLine(executionResult.Message);

        if (executionResult.Success)
        {
            _commandHistory.Push(result.Command);
        }
    }

    private void Redraw()
    {
        // Caller must hold _lock.
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        if (width <= 0 || height <= 0)
            return;

        int outputRows = height - 1;

        var visibleMessages = _messages.TakeLast(outputRows).ToArray();

        for (int row = 0; row < outputRows; row++)
        {
            Console.SetCursorPosition(0, row);
            Console.Write(new string(' ', width));

            if (row < visibleMessages.Length)
            {
                Console.SetCursorPosition(0, row);

                string message = visibleMessages[row];
                Console.Write(message.Length > width ? message[..width] : message);
            }
        }

        // Keep the final row reserved for input.
        Console.SetCursorPosition(0, height - 1);
        Console.Write(new string(' ', width));
        Console.SetCursorPosition(0, height - 1);

        string prompt = "> ";
        Console.Write(prompt);

        string input = _input.ToString();
        int availableWidth = Math.Max(0, width - prompt.Length);

        if (input.Length > availableWidth)
            input = input[^availableWidth..];

        Console.Write(input);

        Console.SetCursorPosition(Math.Min(prompt.Length + input.Length, width - 1), height - 1);
    }
}
