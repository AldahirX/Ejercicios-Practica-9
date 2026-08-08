namespace Complementario3Alda;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
       
        if (string.IsNullOrEmpty(Cal1.Text) || string.IsNullOrEmpty(Cal2.Text) ||
            string.IsNullOrEmpty(Cal3.Text) || string.IsNullOrEmpty(Cal4.Text) ||
            string.IsNullOrEmpty(Cal5.Text))
        {
            ResultLabel.Text = "Por favor, ingresa las 5 calificaciones";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

       
        double c1 = double.Parse(Cal1.Text);
        double c2 = double.Parse(Cal2.Text);
        double c3 = double.Parse(Cal3.Text);
        double c4 = double.Parse(Cal4.Text);
        double c5 = double.Parse(Cal5.Text);

        
        double promedio = (c1 + c2 + c3 + c4 + c5) / 5;

        
        ResultLabel.TextColor = Colors.Green;
        ResultLabel.Text = $"Promedio: {promedio:F2}";

        
        if (promedio >= 7)
        {
            EstadoLabel.Text = "APROBADO";
            EstadoLabel.TextColor = Colors.Green;
        }
        else
        {
            EstadoLabel.Text = "REPROBADO";
            EstadoLabel.TextColor = Colors.Red;
        }
    }
}