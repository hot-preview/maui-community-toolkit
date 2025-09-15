using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class IsStringNotNullOrWhiteSpaceConverterPage : BasePage<IsStringNotNullOrWhiteSpaceConverterViewModel>
{
	public IsStringNotNullOrWhiteSpaceConverterPage(IsStringNotNullOrWhiteSpaceConverterViewModel isStringNotNullOrWhiteSpaceConverterViewModel)
		: base(isStringNotNullOrWhiteSpaceConverterViewModel)
	{
		InitializeComponent();
	}
}