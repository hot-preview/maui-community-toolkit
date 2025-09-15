using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class CompareConverterViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial double SliderValue { get; set; } = 0.5;
}