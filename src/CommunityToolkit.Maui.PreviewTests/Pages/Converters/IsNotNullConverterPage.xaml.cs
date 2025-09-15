using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class IsNotNullConverterPage : BasePage<IsNotNullConverterViewModel>
{
	public IsNotNullConverterPage(IsNotNullConverterViewModel isNotNullConverterViewModel)
		: base(isNotNullConverterViewModel)
	{
		InitializeComponent();
	}
}