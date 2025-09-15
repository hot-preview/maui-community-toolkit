using System.Globalization;
using CommunityToolkit.Maui.Converters;
using CommunityToolkit.Maui.PreviewTests.ViewModels.Essentials;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Essentials;

public partial class SpeechToTextPage : BasePage<SpeechToTextViewModel>
{
	public SpeechToTextPage(SpeechToTextViewModel viewModel) : base(viewModel)
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		await BindingContext.SetLocalesCommand.ExecuteAsync(null);
	}
}

[AcceptEmptyServiceProvider]
partial class PickerLocaleDisplayConverter : BaseConverterOneWay<Locale, string>
{
	public override string DefaultConvertReturnValue { get; set; } = string.Empty;

	public override string ConvertFrom(Locale value, CultureInfo? culture)
	{
		return $"{value.Language} {value.Name}";
	}
}