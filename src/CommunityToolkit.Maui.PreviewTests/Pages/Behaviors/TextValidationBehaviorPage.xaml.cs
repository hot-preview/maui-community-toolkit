using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class TextValidationBehaviorPage : BasePage<TextValidationBehaviorViewModel>
{
	public TextValidationBehaviorPage(TextValidationBehaviorViewModel textValidationBehaviorViewModel)
		: base(textValidationBehaviorViewModel)
	{
		InitializeComponent();
	}
}