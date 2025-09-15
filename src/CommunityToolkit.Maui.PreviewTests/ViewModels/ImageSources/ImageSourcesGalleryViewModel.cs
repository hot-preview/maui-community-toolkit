using CommunityToolkit.Maui.PreviewTests.Models;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.ImageSources;

public partial class ImageSourcesGalleryViewModel() : BaseGalleryViewModel(
[
	SectionModel.Create<GravatarImageSourceViewModel>("GravatarImageSource", Colors.Red, "GravatarImageSource allows you to use as an Image source, a users Gravatar registered image via their email address.")
]);