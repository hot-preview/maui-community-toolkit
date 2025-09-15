using CommunityToolkit.Maui.Views;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Views.LazyView;

partial class MyViewLazyView : LazyView<MyView>
{
	public override async ValueTask LoadViewAsync(CancellationToken token = default)
	{
		await base.LoadViewAsync(token);
	}
}