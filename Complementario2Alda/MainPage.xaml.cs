namespace Complementario2Alda;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        
        if (string.IsNullOrEmpty(NumA.Text) || string.IsNullOrEmpty(NumB.Text))
        {
            ResultLabel.Text = "Por favor, ingresa ambos números";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

       
        double a = double.Parse(NumA.Text);
        double b = double.Parse(NumB.Text);

        
        double resultado = Math.Pow(a + b, 2) / 2;

        
        ResultLabel.TextColor = Colors.Lime;
        ResultLabel.Text = $"Resultado: {resultado:F2}";
        FormulaLabel.Text = $"({a} + {b})² / 2 = {(a + b):F2}² / 2 = {resultado:F2}";
    }
}