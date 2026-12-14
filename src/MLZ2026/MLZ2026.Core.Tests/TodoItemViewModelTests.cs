using MLZ2026.Core.Models;
using MLZ2026.Core.Services;
using MLZ2026.Core.ViewModels;
using MLZ2026.Core.Views;

namespace MLZ2026.Core.Tests;

public class MainViewModelTests : TestsBase
{
    private static readonly string?[] EmptyTexts = ["", " ", "\t", "\r", "   ", null, "\n"];

    [TestCaseSource(nameof(EmptyTexts))]
    public void TestCannotAddEmptyText(string? text)
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();
        viewModel.Title = text;

        viewModel.AddCommand.Execute(null);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo("Please enter a text"));
    }

    [Test]
    public async Task TestInitializedWithExistingData()
    {
        var serviceProvider = CreateServiceCollection()
            .AddTransient<IExternalDataService, TestExternalDataService>()
            .BuildServiceProvider();
        var dataAccess = await serviceProvider.GetRequiredService<IDatabaseServiceFactory>().CreateService();

        var item = new TodoItem { Title = "Bob" };
        List<string> expectedItems = [item.Title];

        await dataAccess.DeleteAll();
        await dataAccess.Insert(item);

        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();

        Assert.That(viewModel.Items, Is.EquivalentTo(expectedItems));
    }

    [Test]
    public async Task TestInitializedWithNoExistingData()
    {
        var serviceProvider = CreateServiceCollection()
            .AddTransient<IExternalDataService, TestExternalDataService>()
            .BuildServiceProvider();
        var dataAccess = await serviceProvider.GetRequiredService<IDatabaseServiceFactory>().CreateService();

        var expectedAddress = new TodoItem { Title = "Max" };
        List<string> expectedItems = [expectedAddress.Title];

        await dataAccess.DeleteAll();

        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();

        Assert.That(viewModel.Items, Is.EquivalentTo(expectedItems));
    }

    [Test]
    public void TestCannotAddWithoutInternet()
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();
        _testNetworkDetector.NetworkAccess = NetworkAccess.None;
        viewModel.Title = "Foo";

        viewModel.AddCommand.Execute(null);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo("No Internet. Please check your internet connection."));
    }

    [TestCaseSource(nameof(EmptyTexts))]
    public void TestCannotSelectEmptyText(string? text)
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();

        viewModel.SelectCommand.Execute(text);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo("Please enter a text"));
    }

    [Test]
    public void TestCannotDeleteNonExistentItem()
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();
        var item = new ViewTodoItem
        {
            Title = "New Item"
        };

        viewModel.DeleteCommand.Execute(item);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo($"Cannot remove item [{item}] because it is not in the list."));
    }

    [Test]
    public void TestCannotDeleteWithoutInternet()
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();
        _testNetworkDetector.NetworkAccess = NetworkAccess.None;

        var item = viewModel.Items.Last();

        viewModel.DeleteCommand.Execute(item);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo("No Internet. Please check your internet connection."));
    }

    [Test]
    public void TestCannotSelectWithoutInternet()
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();
        _testNetworkDetector.NetworkAccess = NetworkAccess.None;

        var item = viewModel.Items.Last();

        viewModel.SelectCommand.Execute(item);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo("No Internet. Please check your internet connection."));
    }

    [Test]
    public void TestAddItem()
    {
        Application.Current = new App();
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();
        viewModel.Title = "Item 1";

        viewModel.AddCommand.Execute(null);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo(""));

        var newItem = viewModel.Items.Last();

        Assert.That(newItem.Title, Is.EqualTo(viewModel.Title));
    }

    [Test]
    public void TestDeleteItem()
    {
        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();

        var item = viewModel.Items.Last();

        viewModel.DeleteCommand.Execute(item);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo(""));
        Assert.That(viewModel.Items, Does.Not.Contain(item));
    }

    [Test]
    public void TestSelectItem()
    {
        Application.Current = new App();

        var serviceProvider = CreateServiceProvider();
        var viewModel = serviceProvider.GetRequiredService<TodoItemListViewModel>();

        var item = viewModel.Items.Last();

        viewModel.SelectCommand.Execute(item);

        Assert.That(_testDialogService.LastMessage, Is.EqualTo(""));
        Assert.That(viewModel.Title, Is.EqualTo(item.Title));
    }

    private class TestExternalDataService : IExternalDataService
    {
        public Task<TodoItem[]> GetTodoItems()
        {
            TodoItem[] result = [new()
            {
                Id = 1,
                Title = "Max",
            },
            new()
            {
                Id = 2,
                Title = "Max2",
            },
            new()
            {
                Id = 3,
                Title = "Max3",
            }];

            return Task.FromResult(result);
        }
    }
}
