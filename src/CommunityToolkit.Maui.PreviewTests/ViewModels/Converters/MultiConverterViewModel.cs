using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class MultiConverterViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial string EnteredName { get; set; } = "Steven";
}