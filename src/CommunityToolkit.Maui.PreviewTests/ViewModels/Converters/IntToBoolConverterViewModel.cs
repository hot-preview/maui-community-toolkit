using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class IntToBoolConverterViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial int Number { get; set; }
}