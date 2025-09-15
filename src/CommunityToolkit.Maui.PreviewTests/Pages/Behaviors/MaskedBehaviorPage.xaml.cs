using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class MaskedBehaviorPage : BasePage<MaskedBehaviorViewModel>
{
	public MaskedBehaviorPage(MaskedBehaviorViewModel maskedBehaviorViewModel)
		: base(maskedBehaviorViewModel)
	{
		InitializeComponent();
	}
}