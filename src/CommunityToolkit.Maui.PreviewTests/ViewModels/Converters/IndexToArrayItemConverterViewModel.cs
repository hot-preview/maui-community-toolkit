using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class IndexToArrayItemConverterViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial int SelectedIndex { get; set; }
}