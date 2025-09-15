using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class EnumToBoolConverterPage : BasePage<EnumToBoolConverterViewModel>
{
	public EnumToBoolConverterPage(EnumToBoolConverterViewModel enumToBoolConverterViewModel)
		: base(enumToBoolConverterViewModel)
	{
		InitializeComponent();
	}
}