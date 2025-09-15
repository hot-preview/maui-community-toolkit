using CommunityToolkit.Maui.PreviewTests.Models;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Alerts;

public partial class AlertsGalleryViewModel() : BaseGalleryViewModel(
[
	SectionModel.Create<SnackbarViewModel>("Snackbar", "Show Snackbar"),
	SectionModel.Create<ToastViewModel>("Toast", "Show Toast")
]);