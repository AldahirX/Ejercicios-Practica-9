using System.Collections.Generic;
using System.Linq;

namespace MatchGameAlda;

public partial class MainPage : ContentPage
{
    Dictionary<Border, string> emojiPorTarjeta = new();

    Border? tarjetaSeleccionada1 = null;
    Border? tarjetaSeleccionada2 = null;
    bool esperandoComparacion = false;

    int paresEncontrados = 0;
    const int totalPares = 8;

    static readonly Color ColorOculto = Color.FromArgb("#3A2E6E");
    static readonly Color ColorRevelado = Color.FromArgb("#FFB800");
    static readonly Color ColorAcertado = Color.FromArgb("#00D9A3");

    public MainPage()
    {
        InitializeComponent();
        
    }

    private void OnJugarTapped(object? sender, TappedEventArgs e)
    {
        MenuView.IsVisible = false;
        GameView.IsVisible = true;
        SetUpGame();
    }

    private void OnMenuTapped(object? sender, TappedEventArgs e)
    {
        GameView.IsVisible = false;
        MenuView.IsVisible = true;
    }

    
    static readonly string[] poolAnimales = new[]
    {
        "🐶","🐱","🐭","🦊","🐻","🐼","🐸","🦁",
        "🐯","🐨","🐰","🐮","🐷","🐔","🐵","🦄",
        "🐙","🦋","🐢","🦉"
    };

    private void SetUpGame()
    {
        Random random = new Random();

        
        List<string> animalesElegidos = poolAnimales
            .OrderBy(_ => random.Next())
            .Take(8)
            .ToList();

        List<string> animalEmoji = new List<string>();
        foreach (string animal in animalesElegidos)
        {
            animalEmoji.Add(animal);
            animalEmoji.Add(animal);
        }

        emojiPorTarjeta.Clear();

        foreach (Border tarjeta in Grid1.Children)
        {
            int index = random.Next(animalEmoji.Count);
            string nextEmoji = animalEmoji[index];
            emojiPorTarjeta[tarjeta] = nextEmoji;
            animalEmoji.RemoveAt(index);

            Label labelInterno = (Label)tarjeta.Content!;
            labelInterno.Text = "❓";
            tarjeta.BackgroundColor = ColorOculto;
            tarjeta.Scale = 1;
        }

        tarjetaSeleccionada1 = null;
        tarjetaSeleccionada2 = null;
        esperandoComparacion = false;
        paresEncontrados = 0;
        LabelIntentos.Text = $"Parejas encontradas: 0 / {totalPares}";
    }

    
    private async Task FlipCardAsync(Border tarjeta, Action cambiarContenido)
    {
        await tarjeta.ScaleXToAsync(0, 70, Easing.CubicIn);
        cambiarContenido();
        await tarjeta.ScaleXToAsync(1, 70, Easing.CubicOut);
    }

    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (esperandoComparacion) return;

        Border tarjetaTocada = (Border)sender!;
        Label labelInterno = (Label)tarjetaTocada.Content!;

        if (labelInterno.Text != "❓") return;

        esperandoComparacion = true; 

        await FlipCardAsync(tarjetaTocada, () =>
        {
            labelInterno.Text = emojiPorTarjeta[tarjetaTocada];
            tarjetaTocada.BackgroundColor = ColorRevelado;
        });

        if (tarjetaSeleccionada1 == null)
        {
            tarjetaSeleccionada1 = tarjetaTocada;
            esperandoComparacion = false; 
            return;
        }

        tarjetaSeleccionada2 = tarjetaTocada;

        
        Border t1 = tarjetaSeleccionada1!;
        Border t2 = tarjetaSeleccionada2!;

        string emoji1 = emojiPorTarjeta[t1];
        string emoji2 = emojiPorTarjeta[t2];

        if (emoji1 == emoji2)
        {
            t1.BackgroundColor = ColorAcertado;
            t2.BackgroundColor = ColorAcertado;

            
            await Task.WhenAll(
                RebotarAsync(t1),
                RebotarAsync(t2)
            );

            tarjetaSeleccionada1 = null;
            tarjetaSeleccionada2 = null;
            esperandoComparacion = false;

            paresEncontrados++;
            LabelIntentos.Text = $"Parejas encontradas: {paresEncontrados} / {totalPares}";

            if (paresEncontrados == totalPares)
            {
                await DisplayAlertAsync("¡Felicidades!", "Encontraste todas las parejas 🎉", "Jugar de nuevo");
                SetUpGame();
            }
        }
        else
        {
            await Task.Delay(500);

            Label labelUno = (Label)t1.Content!;
            Label labelDos = (Label)t2.Content!;

            await Task.WhenAll(
                FlipCardAsync(t1, () => { labelUno.Text = "❓"; t1.BackgroundColor = ColorOculto; }),
                FlipCardAsync(t2, () => { labelDos.Text = "❓"; t2.BackgroundColor = ColorOculto; })
            );

            tarjetaSeleccionada1 = null;
            tarjetaSeleccionada2 = null;
            esperandoComparacion = false;
        }
    }

    private async Task RebotarAsync(Border tarjeta)
    {
        await tarjeta.ScaleToAsync(1.15, 60, Easing.CubicOut);
        await tarjeta.ScaleToAsync(1.0, 60, Easing.CubicIn);
    }
}