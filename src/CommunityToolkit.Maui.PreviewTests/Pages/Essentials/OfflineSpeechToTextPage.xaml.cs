using CommunityToolkit.Maui.PreviewTests.ViewModels.Essentials;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Essentials;

public partial class OfflineSpeechToTextPage : BasePage<OfflineSpeechToTextViewModel>
{
	public OfflineSpeechToTextPage(OfflineSpeechToTextViewModel viewModel) : base(viewModel)
	{
		InitializeComponent();
	}
}