using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;


namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnBuscar_Clicked(object sender, EventArgs e)
        {
            string cidade = txtCidade.Text;

            if (string.IsNullOrWhiteSpace(cidade))
            {
                await DisplayAlert("Atenção", "Digite o nome de uma cidade.", "OK");
                return;
            }

            try
            {
                var tempo = await DataService.GetPrevisao(cidade);

                if (tempo != null)
                {
                    lblResultado.Text = $"📍 Cidade: {cidade}\n" +
                                        $"☁️ Descrição: {tempo.description}\n" +
                                        $"🌡️ Temp. Mínima: {tempo.temp_min}°C\n" +
                                        $"🌡️ Temp. Máxima: {tempo.temp_max}°C\n" +
                                        $"💨 Vento: {tempo.speed} m/s\n" +
                                        $"👁️ Visibilidade: {tempo.visibility} metros\n" +
                                        $"🌅 Nascer do sol: {tempo.sunrise}\n" +
                                        $"🌇 Pôr do sol: {tempo.sunset}";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}
