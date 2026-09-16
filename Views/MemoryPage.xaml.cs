using MemoApp.ViewModels;
using MemoApp.Data;

namespace MemoApp.Views;

public partial class MemoryPage : ContentPage, IQueryAttributable
{
	private readonly MemoryViewModel _vm;

	public MemoryPage(MemoryViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		_vm = vm;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.TryGetValue("level", out var levelObj) && int.TryParse(levelObj?.ToString(), out var lv))
		{
			_vm.Level = (GameLevel)lv;
		}
	}
}
