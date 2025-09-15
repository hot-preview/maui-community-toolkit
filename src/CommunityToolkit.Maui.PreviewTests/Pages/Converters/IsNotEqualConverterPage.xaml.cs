using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class IsNotEqualConverterPage : BasePage<IsNotEqualConverterViewModel>
{
	public IsNotEqualConverterPage(IsNotEqualConverterViewModel notEqualConverterViewModel)
		: base(notEqualConverterViewModel)
	{
		InitializeComponent();
	}
}