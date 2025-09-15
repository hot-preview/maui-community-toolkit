using System.Collections.ObjectModel;
using CommunityToolkit.Maui.PreviewTests.Constants;

namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Views;

public partial class MediaElementCollectionViewViewModel : BaseViewModel
{
	public ObservableCollection<MediaElementDataSource> ItemSource { get; } =
	[
		new(new Uri(StreamingVideoUrls.BuckBunny), "Buck Bunny", 720, 1280),
		new(new Uri(StreamingVideoUrls.ElephantsDream), "Elephants Dream", 720, 1280),
		new(new Uri(StreamingVideoUrls.Sintel), "Sintel", 546, 1280)
	];
}