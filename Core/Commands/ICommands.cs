namespace Core.Commands;

public interface ICommand
{
    string Name { get; }
    void Run(string[] args);
}
