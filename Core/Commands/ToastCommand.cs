using Core.UI.Toasts;

namespace Core.Commands;

public class ToastCommand : ICommand
{
    private readonly ToastBar _toast;

    public ToastCommand(ToastBar toast)
    {
        _toast = toast;
    }

    public string Name => "toast";

    public void Run(string[] args)
    {
        _toast.Show(string.Join(" ", args));
    }
}
