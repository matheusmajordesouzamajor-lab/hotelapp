using System;
using Microsoft.Maui.Controls;

namespace hotel;

public partial class MainPage : ContentPage
{
    int adultos = 0;
    int criancas = 0;

    public MainPage()
    {
        InitializeComponent();

        dtCheckin.Date = DateTime.Today;
        dtCheckout.Date = DateTime.Today.AddDays(1);
    }

    private void MaisAdulto_Clicked(object sender, EventArgs e)
    {
        adultos++;
        lblAdultos.Text = adultos.ToString();
    }

    private void MenosAdulto_Clicked(object sender, EventArgs e)
    {
        if (adultos > 0)
            adultos--;

        lblAdultos.Text = adultos.ToString();
    }

    private void MaisCrianca_Clicked(object sender, EventArgs e)
    {
        criancas++;
        lblCriancas.Text = criancas.ToString();
    }

    private void MenosCrianca_Clicked(object sender, EventArgs e)
    {
        if (criancas > 0)
            criancas--;

        lblCriancas.Text = criancas.ToString();
    }

    private async void Calcular_Clicked(object sender, EventArgs e)
    {
        int dias = 1;

        if (dias <= 0)
        {
            await DisplayAlertAsync("Erro", "Data inválida.", "OK");
            return;
        }

        double valorSuite = pickerSuite.SelectedIndex switch
        {
            0 => 120,
            1 => 220,
            2 => 350,
            _ => 0
        };

        if (valorSuite == 0)
        {
            await DisplayAlertAsync("Erro", "Escolha uma suíte.", "OK");
            return;
        }

        double total = (dias * valorSuite) + (adultos * 50) + (criancas * 25);

        lblResultado.Text = $"Total: R$ {total:F2}";
    }
    private async void Sobre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}