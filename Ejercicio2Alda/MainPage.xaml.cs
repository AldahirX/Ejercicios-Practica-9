namespace Ejercicio2Alda;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            button.Text = "Presioname de nuevo";
        }
    }
}