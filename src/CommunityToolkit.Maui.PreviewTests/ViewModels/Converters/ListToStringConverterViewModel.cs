
namespace CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

public partial class ListToStringConverterViewModel : BaseViewModel
{
	public IReadOnlyList<string> ItemSource { get; } =
	[
		"This",
		"Is",
		"The",
		"ListToStringConverter"
	];
}