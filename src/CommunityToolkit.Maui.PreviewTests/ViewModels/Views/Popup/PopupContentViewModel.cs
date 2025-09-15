using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Views;

public sealed partial class PopupContentViewModel : BaseViewModel
{
	[ObservableProperty]
	public partial string Message { get; private set; } = "";

	internal void SetMessage(string text) => this.Message = text;
}