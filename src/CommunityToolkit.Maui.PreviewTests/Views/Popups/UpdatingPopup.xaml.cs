using CommunityToolkit.Maui.PreviewTests.ViewModels.Views;
using CommunityToolkit.Maui.Views;

namespace CommunityToolkit.Maui.PreviewTests.Views.Popups;

public partial class UpdatingPopup : Popup
{
	public UpdatingPopup(UpdatingPopupViewModel updatingPopupViewModel)
	{
		InitializeComponent();
		BindingContext = updatingPopupViewModel;
		Opened += (_, _) =>
		{
			updatingPopupViewModel.PerformUpdates(3);
		};
	}
}