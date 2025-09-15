using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class IsNotEqualConverterViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial string InputValue { get; set; } = string.Empty;
}