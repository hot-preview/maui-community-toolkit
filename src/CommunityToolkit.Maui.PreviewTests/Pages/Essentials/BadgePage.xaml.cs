using CommunityToolkit.Maui.PreviewTests.ViewModels.Essentials;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Essentials;

public partial class BadgePage : BasePage<BadgeViewModel>
{
	public BadgePage(BadgeViewModel viewModel) : base(viewModel)
	{
		InitializeComponent();
	}
}