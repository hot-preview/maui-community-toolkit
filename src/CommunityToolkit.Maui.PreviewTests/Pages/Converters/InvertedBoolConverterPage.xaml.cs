using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class InvertedBoolConverterPage : BasePage<InvertedBoolConverterViewModel>
{
	public InvertedBoolConverterPage(InvertedBoolConverterViewModel invertedBoolConverterViewModel)
		: base(invertedBoolConverterViewModel)
	{
		InitializeComponent();
	}
}