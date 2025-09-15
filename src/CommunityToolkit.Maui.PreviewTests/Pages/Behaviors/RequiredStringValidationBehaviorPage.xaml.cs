using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class RequiredStringValidationBehaviorPage : BasePage<RequiredStringValidationBehaviorViewModel>
{
	public RequiredStringValidationBehaviorPage(RequiredStringValidationBehaviorViewModel requiredStringValidationBehaviorViewModel)
		: base(requiredStringValidationBehaviorViewModel)
	{
		InitializeComponent();
	}
}