using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.PreviewTests.ViewModels.Views;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Views;

public partial class RatingViewShowcasePage : BasePage<RatingViewShowcaseViewModel>
{
	readonly List<double> ratings = [];

	public RatingViewShowcasePage(RatingViewShowcaseViewModel viewModel) : base(viewModel)
	{
		InitializeComponent();
	}

	void ReviewSummaryRatingChanged(object sender, RatingChangedEventArgs e)
	{
		ratings.Add(e.Rating);
		if (BindingContext is RatingViewShowcaseViewModel viewModel)
		{
			viewModel.ReviewSummaryCount = ratings.Count;
			viewModel.ReviewSummaryAverage = ratings.Average(x => x);
		}
	}
}