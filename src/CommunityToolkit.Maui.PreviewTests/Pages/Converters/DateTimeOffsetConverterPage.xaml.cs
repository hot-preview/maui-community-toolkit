using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class DateTimeOffsetConverterPage : BasePage<DateTimeOffsetConverterViewModel>
{
	public DateTimeOffsetConverterPage(DateTimeOffsetConverterViewModel dateTimeOffsetConverterViewModel)
		: base(dateTimeOffsetConverterViewModel)
	{
		InitializeComponent();
	}
}