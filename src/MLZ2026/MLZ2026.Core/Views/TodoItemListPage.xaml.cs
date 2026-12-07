using MLZ2026.Core.ViewModels;

namespace MLZ2026.Core.Views;

public partial class TodoItemListPage : ContentPage
{
	public TodoItemListPage(TodoItemListViewModel viewModel)
	{
		InitializeComponent();
		
		BindingContext = viewModel;
	}
}
