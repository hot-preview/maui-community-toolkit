using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class MathExpressionConverterPage : BasePage<MathExpressionConverterViewModel>
{
	public MathExpressionConverterPage(MathExpressionConverterViewModel mathExpressionConverterViewModel)
		: base(mathExpressionConverterViewModel)
	{
		InitializeComponent();
	}
}