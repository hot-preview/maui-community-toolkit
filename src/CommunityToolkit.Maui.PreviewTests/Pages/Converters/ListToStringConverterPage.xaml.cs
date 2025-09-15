using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class ListToStringConverterPage : BasePage<ListToStringConverterViewModel>
{
	public ListToStringConverterPage(ListToStringConverterViewModel listToStringConverterViewModel)
		: base(listToStringConverterViewModel)
	{
		InitializeComponent();
	}
}