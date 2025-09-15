using CommunityToolkit.Maui.PreviewTests.ViewModels.Layouts;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Layouts;

public partial class DockLayoutPage : BasePage<DockLayoutViewModel>
{
	public DockLayoutPage(DockLayoutViewModel dockLayoutViewModel)
		: base(dockLayoutViewModel)
	{
		InitializeComponent();
	}
}