using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class DoubleToIntConverterViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial double Input { get; set; }
}