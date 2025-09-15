using CommunityToolkit.Maui.PreviewTests.ViewModels.Views;
using Microsoft.Maui.Maps;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Views;

public partial class BasicMapsPage : BasePage<BasicMapsViewModel>
{
	public BasicMapsPage(BasicMapsViewModel mapsViewModel) : base(mapsViewModel) => InitializeComponent();

	void MapTypePicker_OnSelectedIndexChanged(object? sender, EventArgs e)
	{
		BasicMap.MapType = (MapType)MapTypePicker.SelectedIndex;
	}

	void Button_OnClicked(object? sender, EventArgs e)
	{
		BasicMap.MoveToRegion(MapSpan.FromCenterAndRadius(new Location(50, 6), Distance.FromKilometers(1)));
	}
}