namespace MLZ2026.Core.Services;

public static class DialogServiceExtensions
{
    public static Task<bool> Ask(this IDialogService dialogService, string title, string description)
    {
        return dialogService.Ask(title, description, "yes", "no");
    }

    public static Task Show(this IDialogService dialogService, string title, string description)
    {
        return dialogService.Show(title, description, "ok");
    }

    public static Task ShowError(this IDialogService dialogService, string description)
    {
        return dialogService.Show("Error", description);
    }
}