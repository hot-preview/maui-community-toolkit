using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class DoubleToIntConverterPage : BasePage<DoubleToIntConverterViewModel>
{
	public DoubleToIntConverterPage(DoubleToIntConverterViewModel doubleToIntConverterViewModel)
		: base(doubleToIntConverterViewModel)
	{
		InitializeComponent();
	}
}