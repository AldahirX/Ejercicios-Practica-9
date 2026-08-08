namespace Complementario4Alda;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        
        if (string.IsNullOrEmpty(NumeroInput.Text))
        {
            ResultLabel.Text = "Por favor, ingresa un número";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

       
        int numero = int.Parse(NumeroInput.Text);

        
        if (numero <= 0)
        {
            ResultLabel.Text = "El número debe ser positivo (mayor que 0)";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

       
        long cuadrado = (long)Math.Pow(numero, 2);
        long cubo = (long)Math.Pow(numero, 3);

        
        ResultLabel.TextColor = Colors.Green;
        ResultLabel.Text = $"Número: {numero}";
        DetalleLabel.Text = $"Cuadrado: {numero}² = {cuadrado}\nCubo: {numero}³ = {cubo}";
    }
}