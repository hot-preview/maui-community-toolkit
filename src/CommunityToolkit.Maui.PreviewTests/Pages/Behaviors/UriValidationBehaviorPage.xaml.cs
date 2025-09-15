using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class UriValidationBehaviorPage : BasePage<UriValidationBehaviorViewModel>
{
	public UriValidationBehaviorPage(UriValidationBehaviorViewModel uriValidationBehaviorViewModel)
		: base(uriValidationBehaviorViewModel)
	{
		InitializeComponent();
	}
}