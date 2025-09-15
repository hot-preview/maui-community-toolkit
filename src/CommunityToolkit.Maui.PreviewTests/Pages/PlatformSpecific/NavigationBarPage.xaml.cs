using CommunityToolkit.Maui.PreviewTests.ViewModels.PlatformSpecific;

namespace CommunityToolkit.Maui.PreviewTests.Pages.PlatformSpecific;

public partial class NavigationBarPage : BasePage<NavigationBarAndroidViewModel>
{
	public NavigationBarPage(NavigationBarAndroidViewModel vm) : base(vm)
	{
		InitializeComponent();
	}
}