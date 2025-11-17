using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Evento ev = new Evento
            {
                Nome = txt_nome.Text,
                Local = txt_local.Text,
                Participantes = int.Parse(txt_participantes.Text),
                CustoPorParticipante = double.Parse(txt_custo.Text),
                DataInicio = dt_inicio.Date,
                DataFim = dt_fim.Date
            };

            await Navigation.PushAsync(new ResumoEvento()
            {
                BindingContext = ev
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
