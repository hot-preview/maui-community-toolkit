using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class SelectAllTextBehaviorPage : BasePage<SelectAllTextBehaviorViewModel>
{
	public SelectAllTextBehaviorPage(SelectAllTextBehaviorViewModel selectAllTextBehaviorViewModel)
		: base(selectAllTextBehaviorViewModel)
	{
		InitializeComponent();
	}
}