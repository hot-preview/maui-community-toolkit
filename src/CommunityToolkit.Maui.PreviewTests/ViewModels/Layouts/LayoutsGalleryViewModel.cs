using CommunityToolkit.Maui.PreviewTests.Models;
using CommunityToolkit.Maui.PreviewTests.Pages.Layouts;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Layouts;

public partial class LayoutsGalleryViewModel() : BaseGalleryViewModel(
[
	SectionModel.Create<StateContainerViewModel>(nameof(StateContainerPage), "Properties enabling any Layout derived element to become state-aware"),
	SectionModel.Create<UniformItemsLayoutViewModel>(nameof(UniformItemsLayoutPage), "A Grid where all rows and columns have the same size"),
	SectionModel.Create<DockLayoutViewModel>(nameof(DockLayoutPage), "A layout that positions its child elements along the edges of the container.")
]);