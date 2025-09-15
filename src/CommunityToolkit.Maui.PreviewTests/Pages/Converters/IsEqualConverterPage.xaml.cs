using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class IsEqualConverterPage : BasePage<IsEqualConverterViewModel>
{
	public IsEqualConverterPage(IsEqualConverterViewModel equalConverterViewModel)
		: base(equalConverterViewModel)
	{
		InitializeComponent();
	}
}