using LZ1.Core.Services;

namespace LZ1.App.Services;

public class DialogService : IDialogService
{
    public async Task<bool> AskAsync(string message)
    {
        return !await GetMainPage().DisplayAlertAsync("Confirm", message, "Yes", "No");
    }

    public Task Show(string message)
    {
        return GetMainPage().DisplayAlertAsync("Message", message, "OK");
    }

    private static Page GetMainPage()
    {
        var result = Application.Current?.Windows[0].Page;

        return result ?? throw new InvalidOperationException($"[{nameof(GetMainPage)}]: Could not find a page in the default window.");
    }
}