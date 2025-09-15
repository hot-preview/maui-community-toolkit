using CommunityToolkit.Maui.PreviewTests.Models;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.PlatformSpecific;

public sealed partial class PlatformSpecificGalleryViewModel() : BaseGalleryViewModel(
[
	SectionModel.Create<NavigationBarAndroidViewModel>("NavigationBar (Android)", "Change the Navigation Bar color on Android"),
]);