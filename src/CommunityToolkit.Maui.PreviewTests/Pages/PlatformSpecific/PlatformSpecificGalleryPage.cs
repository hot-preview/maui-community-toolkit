using CommunityToolkit.Maui.PreviewTests.ViewModels.PlatformSpecific;

namespace CommunityToolkit.Maui.PreviewTests.Pages;

public class PlatformSpecificGalleryPage(IDeviceInfo deviceInfo, PlatformSpecificGalleryViewModel viewModel) : BaseGalleryPage<PlatformSpecificGalleryViewModel>("Platform Specific", deviceInfo, viewModel)
{
}