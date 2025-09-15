using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class EventToCommandBehaviorPage : BasePage<EventToCommandBehaviorViewModel>
{
	public EventToCommandBehaviorPage(EventToCommandBehaviorViewModel eventToCommandBehaviorViewModel)
		: base(eventToCommandBehaviorViewModel)
	{
		InitializeComponent();
	}
}