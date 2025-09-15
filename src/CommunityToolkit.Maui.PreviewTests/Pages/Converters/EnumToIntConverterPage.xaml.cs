using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class EnumToIntConverterPage : BasePage<EnumToIntConverterViewModel>
{
	public EnumToIntConverterPage(EnumToIntConverterViewModel enumToIntConverterViewModel)
		: base(enumToIntConverterViewModel)
	{
		InitializeComponent();
	}
}