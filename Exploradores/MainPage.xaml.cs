namespace Exploradores;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        BrujulaView.Drawable = new BrujulaDrawable();
        IconoMatematicas.Drawable = new IconDrawable { TipoIcono = IconDrawable.Tipo.Cruz, Color = Color.FromArgb("#6B9B5E") };
        IconoLetras.Drawable = new IconDrawable { TipoIcono = IconDrawable.Tipo.Documento, Color = Color.FromArgb("#F2A93B") };
        IconoAnimales.Drawable = new IconDrawable { TipoIcono = IconDrawable.Tipo.Huella, Color = Color.FromArgb("#E85D4D") };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await BrujulaView.RotateTo(-12, 300, Easing.CubicInOut);
        await BrujulaView.RotateTo(12, 500, Easing.CubicInOut);
        await BrujulaView.RotateTo(0, 300, Easing.CubicInOut);
    }

    private async void Matematicas_Clicked(object sender, TappedEventArgs e)
        => await Navigation.PushAsync(new JuegoPage("Matemáticas"));

    private async void Letras_Clicked(object sender, TappedEventArgs e)
        => await Navigation.PushAsync(new JuegoPage("Letras"));

    private async void Animales_Clicked(object sender, TappedEventArgs e)
        => await Navigation.PushAsync(new JuegoPage("Animales"));
}