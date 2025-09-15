using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class ItemTappedEventArgsConverterPage : BasePage<ItemTappedEventArgsConverterViewModel>
{
	public ItemTappedEventArgsConverterPage(ItemTappedEventArgsConverterViewModel itemTappedEventArgsViewModel)
		: base(itemTappedEventArgsViewModel)
	{
		InitializeComponent();
	}
}