using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class CharactersValidationBehaviorPage : BasePage<CharactersValidationBehaviorViewModel>
{
	public CharactersValidationBehaviorPage(CharactersValidationBehaviorViewModel charactersValidationBehaviorViewModel)
		: base(charactersValidationBehaviorViewModel)
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
	{
		base.OnAppearing();

		CharacterTypePicker.SelectedIndex = 3;
	}
}