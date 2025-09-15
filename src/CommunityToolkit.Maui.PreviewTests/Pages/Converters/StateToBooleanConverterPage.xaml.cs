using CommunityToolkit.Maui.PreviewTests.Pages;
using CommunityToolkit.Maui.PreviewTests.ViewModels.Converters;

namespace CommunityToolkit.Maui.PreviewTests;

public partial class StateToBooleanConverterPage : BasePage<StateToBooleanConverterViewModel>
{
	public StateToBooleanConverterPage(StateToBooleanConverterViewModel stateToBooleanConverterViewModel)
		: base(stateToBooleanConverterViewModel)
	{
		InitializeComponent();
	}
}