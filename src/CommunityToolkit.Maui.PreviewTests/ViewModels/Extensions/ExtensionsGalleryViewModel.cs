using CommunityToolkit.Maui.Core.Platform;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.PreviewTests.Models;
using CommunityToolkit.Maui.PreviewTests.ViewModels.Extensions;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class ExtensionsGalleryViewModel() : BaseGalleryViewModel(
[
	SectionModel.Create<ColorAnimationExtensionsViewModel>(nameof(ColorAnimationExtensions), "Extension methods that provide color animations"),
	SectionModel.Create<KeyboardExtensionsViewModel>(nameof(KeyboardExtensions), "Extension methods that provide keyboard interactions")
]);