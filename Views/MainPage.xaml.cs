using System.Globalization;
using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	private readonly MainViewModel _viewModel = new();

	public MainPage() => InitializeComponent();

	void OnConvertir(object sender, EventArgs e)
	{
		string texto = txtCelsius.Text?.Replace(',', '.') ?? "";

		if (double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double celsius))
		{
			double fahrenheit = _viewModel.CelsiusAFahrenheit(celsius);
			lblResultado.Text = $"{celsius} °C = {fahrenheit:0.##} °F";
		}
		else
		{
			lblResultado.Text = "Ingresa un número válido";
		}
	}
}
