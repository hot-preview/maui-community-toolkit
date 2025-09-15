using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class EmailValidationBehaviorPage : BasePage<EmailValidationBehaviorViewModel>
{
	public EmailValidationBehaviorPage(EmailValidationBehaviorViewModel emailValidationBehaviorViewModel)
		: base(emailValidationBehaviorViewModel)
	{
		InitializeComponent();
	}
}