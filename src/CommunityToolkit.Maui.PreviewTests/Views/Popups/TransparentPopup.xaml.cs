namespace CommunityToolkit.Maui.PreviewTests.Views.Popups;

public partial class TransparentPopup : Maui.Views.Popup
{
	public TransparentPopup() => InitializeComponent();

	async void CloseButtonClicked(object? sender, EventArgs args)
	{
		await CloseAsync();
	}
}