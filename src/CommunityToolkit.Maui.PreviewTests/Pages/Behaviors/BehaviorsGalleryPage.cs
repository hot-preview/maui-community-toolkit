using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class BehaviorsGalleryPage : BaseGalleryPage<BehaviorsGalleryViewModel>
{
	public BehaviorsGalleryPage(IDeviceInfo deviceInfo, BehaviorsGalleryViewModel behaviorsGalleryViewModel)
		: base("Behaviors", deviceInfo, behaviorsGalleryViewModel)
	{
#if ANDROID || IOS
		AddStatusBarBehavior();
#endif
	}

#if ANDROID || IOS
	void AddStatusBarBehavior()
	{
		Behaviors.Add(new CommunityToolkit.Maui.Behaviors.StatusBarBehavior
		{
			StatusBarColor = Color.FromRgb(25, 118, 210),
			StatusBarStyle = Core.StatusBarStyle.LightContent,
			ApplyOn = CommunityToolkit.Maui.Behaviors.StatusBarApplyOn.OnPageNavigatedTo,
		});
	}
#endif
}