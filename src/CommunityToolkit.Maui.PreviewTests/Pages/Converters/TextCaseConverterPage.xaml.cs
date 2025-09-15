using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class TextCaseConverterPage : BasePage<TextCaseConverterViewModel>
{
	public TextCaseConverterPage(TextCaseConverterViewModel textCaseConverterViewModel)
		: base(textCaseConverterViewModel)
	{
		InitializeComponent();
	}
}