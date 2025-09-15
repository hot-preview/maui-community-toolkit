using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class IsNullConverterPage : BasePage<IsNullConverterViewModel>
{
	public IsNullConverterPage(IsNullConverterViewModel isNullConverterViewModel)
		: base(isNullConverterViewModel)
	{
		InitializeComponent();
	}
}