namespace MLZ2026.Core.Services;

public class DialogService : IDialogService
{
    public Task Show(string title, string description, string cancel)
    {
        return Shell.Current.DisplayAlertAsync(title, description, cancel);
    }

    public Task<bool> Ask(string title, string description, string accept, string cancel)
    {
        return Shell.Current.DisplayAlertAsync(title, description, accept, cancel);
    }
}