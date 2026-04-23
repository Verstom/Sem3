namespace lillescasS3.Views;

public partial class Registro : ContentPage
{
    public Registro()
    {
        InitializeComponent();
    }

    private void OnEnviarClicked(object sender, EventArgs e)
    {
        DisplayAlert("Mensaje", "Inscripción enviada", "OK");
    }

    private async void OnCarreraChanged(object sender, EventArgs e)
    {
        await DisplayAlert("Carrera", "Elegiste una carrera", "OK");
    }

    private async void OnModalidadChanged(object sender, EventArgs e)
    {
        await DisplayAlert("Modalidad", "Elegiste modalidad", "OK");
    }

    private async void OnCampusChanged(object sender, EventArgs e)
    {
        await DisplayAlert("Campus", "Elegiste campus", "OK");
    }
}