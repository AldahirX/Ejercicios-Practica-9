namespace Complementario5Alda;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        
        if (string.IsNullOrEmpty(BaseInput.Text) || string.IsNullOrEmpty(AlturaInput.Text))
        {
            ResultLabel.Text = "Por favor, ingresa base y altura";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

        
        double baseRect = double.Parse(BaseInput.Text);
        double altura = double.Parse(AlturaInput.Text);

        
        if (baseRect <= 0 || altura <= 0)
        {
            ResultLabel.Text = "Base y altura deben ser mayores que 0";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

        
        double perimetro = 2 * (baseRect + altura);
        double superficie = baseRect * altura;

        
        ResultLabel.TextColor = Colors.White;
        ResultLabel.Text = $"Base: {baseRect:F2}  Altura: {altura:F2}";
        DetalleLabel.Text = $"Perímetro: {perimetro:F2}\nSuperficie: {superficie:F2}";
    }
}