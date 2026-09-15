using MemoApp.ViewModels;

namespace MemoApp.Views;

public partial class MemoryPage : ContentPage
{
	public MemoryPage(MemoryViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}