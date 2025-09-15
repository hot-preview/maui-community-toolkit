using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;
namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class TouchBehaviorPage : BasePage<TouchBehaviorViewModel>
{
	public TouchBehaviorPage(TouchBehaviorViewModel viewModel)
		: base(viewModel)
	{
		InitializeComponent();
	}
}