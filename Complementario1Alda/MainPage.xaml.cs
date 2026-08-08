namespace Complementario1Alda;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnInvertirClicked(object sender, EventArgs e)
    {
        
        int n1 = int.Parse(Num1.Text);
        int n2 = int.Parse(Num2.Text);
        int n3 = int.Parse(Num3.Text);
        int n4 = int.Parse(Num4.Text);

        
        string original = $"{n1}, {n2}, {n3}, {n4}";
        string invertido = $"{n4}, {n3}, {n2}, {n1}";

        
        ResultLabel.TextColor = Colors.Green;
        ResultLabel.Text = $"Original: {original}\nInvertido: {invertido}";
    }
}