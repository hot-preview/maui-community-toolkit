using CommunityToolkit.Maui.PreviewTests.ViewModels.Essentials;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Essentials;

public partial class FolderPickerPage : BasePage<FolderPickerViewModel>
{
	public FolderPickerPage(FolderPickerViewModel viewModel) : base(viewModel)
	{
		InitializeComponent();
	}
}