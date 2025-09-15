using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class IntToBoolConverterPage : BasePage<IntToBoolConverterViewModel>
{
	public IntToBoolConverterPage(IntToBoolConverterViewModel intToBoolConverterViewModel)
		: base(intToBoolConverterViewModel)
	{
		InitializeComponent();
	}
}