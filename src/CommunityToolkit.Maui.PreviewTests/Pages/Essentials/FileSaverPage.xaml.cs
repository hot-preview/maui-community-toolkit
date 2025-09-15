using CommunityToolkit.Maui.PreviewTests.ViewModels.Essentials;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Essentials;

public partial class FileSaverPage : BasePage<FileSaverViewModel>
{
	public FileSaverPage(FileSaverViewModel viewModel) : base(viewModel)
	{
		InitializeComponent();
	}
}