using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class MultiMathExpressionConverterPage : BasePage<MultiMathExpressionConverterViewModel>
{
	public MultiMathExpressionConverterPage(MultiMathExpressionConverterViewModel mathExpressionConverterViewModel)
		: base(mathExpressionConverterViewModel)
	{
		InitializeComponent();
	}
}