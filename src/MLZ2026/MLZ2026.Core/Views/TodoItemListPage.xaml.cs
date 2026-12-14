using MLZ2026.Core.ViewModels;

namespace MLZ2026.Core.Views;

public partial class TodoItemListPage : ContentPage
{
	public TodoItemListPage(TodoItemListViewModel viewModel)
	{
		BindingContext = ViewModel = viewModel;
		
		InitializeComponent();
	}

	public TodoItemListViewModel ViewModel { get; set; }
}
