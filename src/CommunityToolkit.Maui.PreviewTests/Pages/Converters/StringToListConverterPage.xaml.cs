using CommunityToolkit.Maui.Converters;
using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Converters;

public partial class StringToListConverterPage : BasePage<StringToListConverterViewModel>
{
	public StringToListConverterPage(StringToListConverterViewModel stringToListConverterViewModel)
		: base(stringToListConverterViewModel)
	{
		Resources.Add(nameof(StringToListConverter), new StringToListConverter
		{
			SplitOptions = StringSplitOptions.RemoveEmptyEntries,
			Separators = [",", ".", ";"]
		});

		InitializeComponent();
	}
}