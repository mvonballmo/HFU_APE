using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MLZ2026.Core.Services;
using DetailPage = MLZ2026.Core.Views.DetailPage;

namespace MLZ2026.Core.ViewModels;

public partial class TodoItemListViewModel : ObservableObject
{
    private bool _isInitialized;

    [ObservableProperty] private ObservableCollection<ViewTodoItem> _items = [];
    [ObservableProperty] private bool _connected = true;
    [ObservableProperty] private string _title = "Todo #1";
    [ObservableProperty] private DateOnly _dueDate = DateOnly.FromDateTime(DateTime.Today);

    private readonly INetworkDetector _networkDetector;
    private readonly IDialogService _dialogService;
    private readonly IDatabaseServiceFactory _databaseServiceFactory;

    public TodoItemListViewModel(INetworkDetector networkDetector, IDialogService dialogService,
        IDatabaseServiceFactory databaseServiceFactory)
    {
        _networkDetector = networkDetector ?? throw new ArgumentNullException(nameof(networkDetector));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        _databaseServiceFactory =
            databaseServiceFactory ?? throw new ArgumentNullException(nameof(databaseServiceFactory));

        _networkDetector.ConnectivityChanged += (_, args) => OnConnectivityChanged(args);
    }

    public bool IsConnected => _networkDetector.NetworkAccess == NetworkAccess.Internet;

    private bool OnConnectivityChanged(ConnectivityChangedEventArgs args)
    {
        return Connected = args.NetworkAccess == NetworkAccess.Internet;
    }

    private async Task<bool> ValidateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            await ShowEmptyTextErrorMessage();

            // TODO Use a logger instead.
            Debug.WriteLine("Text is empty");

            return false;
        }

        return true;
    }

    [RelayCommand]
    private async Task AppearingAsync()
    {
        if (!_isInitialized)
        {
            await LoadInitialItems();

            _isInitialized = true;
        }
    }

    [RelayCommand]
    private async Task Add()
    {
        if (_networkDetector.NetworkAccess != NetworkAccess.Internet)
        {
            await _dialogService.ShowError("No Internet. Please check your internet connection.");

            return;
        }

        if (await ValidateText(Title))
        {
            var item = new ViewTodoItem
            {
                Title = Title
            };

            Items.Add(item);

            var databaseService = await _databaseServiceFactory.CreateService();

            await databaseService.Insert(ViewTodoItem.ToDatabaseTodoItem(item));
        }
    }

    [RelayCommand]
    private async Task Delete(ViewTodoItem item)
    {
        var canDelete = await _dialogService.Ask("Confirm delete", "Are you sure you want to delete this item?");

        if (canDelete)
        {
            if (Items.Remove(item))
            {
                var databaseService = await _databaseServiceFactory.CreateService();

                await databaseService.Insert(ViewTodoItem.ToDatabaseTodoItem(item));
            }
            else
            {
                await _dialogService.ShowError($"Cannot remove item [{item}] because it is not in the list.");
            }
        }
    }

    [RelayCommand]
    private async Task Select(ViewTodoItem item)
    {
        // TODO Use the dictionary instead.
        // Figure out how to test the Shell <https://software-engineering-corner.zuehlke.com/how-to-test-a-net-maui-app-part-1#heading-testing-of-a-view-model>
        await Shell.Current.GoToAsync($"{nameof(DetailPage)}?{nameof(DetailViewModel.Text)}={item}");
    }

    private async Task ShowEmptyTextErrorMessage()
    {
        await _dialogService.ShowError("Please enter a text");
    }

    private async Task LoadInitialItems()
    {
        var databaseService = await _databaseServiceFactory.CreateService();

        var items = await databaseService.GetItems().ToListAsync();

        foreach (var item in items)
        {
            Items.Add(ViewTodoItem.FromDatabaseTodoItem(item));
        }
    }
}