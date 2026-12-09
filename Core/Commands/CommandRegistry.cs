using System;
using System.Collections.Generic;

namespace Core.Commands;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommand> _commands = new();

    public void Register(ICommand command)
    {
        _commands[command.Name] = command;
    }

    public bool TryExecute(string input)
    {
        if (!input.StartsWith("/"))
            return false;

        var parts = input[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return false;

        var cmd = parts[0].ToLower();
        var args = parts.Length > 1 ? parts[1..] : [];

        if (_commands.TryGetValue(cmd, out var command))
        {
            command.Run(args);
            return true;
        }

        return false;
    }
}
