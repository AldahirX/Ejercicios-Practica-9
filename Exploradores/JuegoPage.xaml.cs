using System.Linq;
using System.Collections.Generic;
using Exploradores.Models;
using Microsoft.Maui.Controls.Shapes;
using Plugin.Maui.Audio;

namespace Exploradores;

public partial class JuegoPage : ContentPage
{
    private List<Pregunta> preguntas;
    private int preguntaActual = 0;
    private int puntos = 0;
    private string materia;
    private List<Ellipse> huellas = new();
    private readonly IAudioManager audioManager = AudioManager.Current;
    private readonly Random rnd = new();
    private const int TOTAL_PREGUNTAS = 10; 

    public JuegoPage(string materia)
    {
        InitializeComponent();

        this.materia = materia;
        MateriaLabel.Text = materia;

       
        var todasLasPreguntas = ObtenerTodasLasPreguntas(materia);
        preguntas = SeleccionarPreguntasAleatorias(todasLasPreguntas, TOTAL_PREGUNTAS);
        MezclarPreguntas();

        ConstruirSendero();
        MostrarPregunta();
    }

   
    private List<Pregunta> SeleccionarPreguntasAleatorias(List<Pregunta> todas, int cantidad)
    {
        if (todas.Count <= cantidad)
            return todas.OrderBy(p => rnd.Next()).ToList();

        return todas.OrderBy(p => rnd.Next()).Take(cantidad).ToList();
    }

    private void MezclarPreguntas()
    {
        
        preguntas = preguntas.OrderBy(p => rnd.Next()).ToList();

        
        foreach (var p in preguntas)
        {
            string textoCorrecta = p.Respuestas[p.RespuestaCorrecta];
            var mezcladas = p.Respuestas.OrderBy(r => rnd.Next()).ToArray();
            p.Respuestas = mezcladas;
            p.RespuestaCorrecta = Array.IndexOf(mezcladas, textoCorrecta);
        }
    }

    private void ConstruirSendero()
    {
        SenderoLayout.Children.Clear();
        huellas.Clear();

        for (int i = 0; i < preguntas.Count; i++)
        {
            var punto = new Ellipse
            {
                WidthRequest = 12,
                HeightRequest = 12,
                Fill = new SolidColorBrush(Color.FromArgb("#D8CBB0"))
            };
            huellas.Add(punto);
            SenderoLayout.Children.Add(punto);
        }
    }

    private async void ActualizarSendero()
    {
        for (int i = 0; i < huellas.Count; i++)
        {
            var color = i < preguntaActual ? Color.FromArgb("#F2A93B") : Color.FromArgb("#D8CBB0");
            huellas[i].Fill = new SolidColorBrush(color);
        }

        if (preguntaActual > 0 && preguntaActual <= huellas.Count)
        {
            var actual = huellas[preguntaActual - 1];
            await actual.ScaleTo(1.5, 120, Easing.CubicOut);
            await actual.ScaleTo(1, 120, Easing.CubicIn);
        }
    }

    
    private List<Pregunta> ObtenerTodasLasPreguntas(string materia)
    {
        switch (materia)
        {
            case "Matemáticas":
                return ObtenerPreguntasMatematicas();

            case "Letras":
                return ObtenerPreguntasLetras();

            case "Animales":
                return ObtenerPreguntasAnimales();

            default:
                return new List<Pregunta>();
        }
    }

   
    private List<Pregunta> ObtenerPreguntasMatematicas()
    {
        return new List<Pregunta>
        {
            // Sumas
            new Pregunta("¿Cuánto es 5 + 4?", new[] { "8", "9", "10" }, 1),
            new Pregunta("¿Cuánto es 7 + 3?", new[] { "9", "10", "11" }, 1),
            new Pregunta("¿Cuánto es 6 + 6?", new[] { "11", "12", "13" }, 1),
            new Pregunta("¿Cuánto es 8 + 8?", new[] { "14", "15", "16" }, 2),
            new Pregunta("¿Cuánto es 9 + 7?", new[] { "15", "16", "17" }, 1),
            new Pregunta("¿Cuánto es 12 + 8?", new[] { "18", "19", "20" }, 2),
            new Pregunta("¿Cuánto es 15 + 5?", new[] { "18", "19", "20" }, 2),
            new Pregunta("¿Cuánto es 11 + 9?", new[] { "19", "20", "21" }, 1),
            new Pregunta("¿Cuánto es 14 + 6?", new[] { "18", "19", "20" }, 2),
            new Pregunta("¿Cuánto es 13 + 7?", new[] { "19", "20", "21" }, 1),
            
            // Restas
            new Pregunta("¿Cuánto es 10 - 4?", new[] { "5", "6", "7" }, 1),
            new Pregunta("¿Cuánto es 15 - 7?", new[] { "7", "8", "9" }, 1),
            new Pregunta("¿Cuánto es 20 - 8?", new[] { "10", "11", "12" }, 2),
            new Pregunta("¿Cuánto es 18 - 9?", new[] { "8", "9", "10" }, 1),
            new Pregunta("¿Cuánto es 25 - 10?", new[] { "13", "14", "15" }, 2),
            new Pregunta("¿Cuánto es 30 - 15?", new[] { "12", "15", "18" }, 1),
            new Pregunta("¿Cuánto es 22 - 8?", new[] { "12", "13", "14" }, 2),
            new Pregunta("¿Cuánto es 17 - 9?", new[] { "6", "7", "8" }, 2),
            new Pregunta("¿Cuánto es 24 - 6?", new[] { "16", "17", "18" }, 2),
            new Pregunta("¿Cuánto es 19 - 11?", new[] { "6", "7", "8" }, 2),
            
            // Multiplicaciones
            new Pregunta("¿Cuánto es 2 x 3?", new[] { "4", "5", "6" }, 2),
            new Pregunta("¿Cuánto es 4 x 2?", new[] { "6", "7", "8" }, 2),
            new Pregunta("¿Cuánto es 3 x 4?", new[] { "10", "11", "12" }, 2),
            new Pregunta("¿Cuánto es 5 x 2?", new[] { "8", "9", "10" }, 2),
            new Pregunta("¿Cuánto es 2 x 6?", new[] { "10", "11", "12" }, 2),
            new Pregunta("¿Cuánto es 3 x 5?", new[] { "13", "14", "15" }, 2),
            new Pregunta("¿Cuánto es 4 x 4?", new[] { "14", "15", "16" }, 2),
            new Pregunta("¿Cuánto es 2 x 8?", new[] { "14", "15", "16" }, 2),
            new Pregunta("¿Cuánto es 5 x 3?", new[] { "13", "14", "15" }, 2),
            new Pregunta("¿Cuánto es 6 x 2?", new[] { "10", "11", "12" }, 2),
            
            // Divisiones
            new Pregunta("¿Cuánto es 20 ÷ 4?", new[] { "4", "5", "6" }, 1),
            new Pregunta("¿Cuánto es 15 ÷ 3?", new[] { "3", "4", "5" }, 2),
            new Pregunta("¿Cuánto es 18 ÷ 6?", new[] { "2", "3", "4" }, 1),
            new Pregunta("¿Cuánto es 12 ÷ 3?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuánto es 24 ÷ 6?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuánto es 16 ÷ 4?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuánto es 30 ÷ 5?", new[] { "4", "5", "6" }, 2),
            new Pregunta("¿Cuánto es 42 ÷ 7?", new[] { "4", "5", "6" }, 2),
            new Pregunta("¿Cuánto es 27 ÷ 3?", new[] { "7", "8", "9" }, 2),
            new Pregunta("¿Cuánto es 36 ÷ 6?", new[] { "4", "5", "6" }, 2),
            
            // Comparaciones
            new Pregunta("¿Cuál número es mayor?", new[] { "45", "54", "Son iguales" }, 1),
            new Pregunta("¿Cuál número es mayor?", new[] { "78", "87", "Son iguales" }, 1),
            new Pregunta("¿Cuál número es mayor?", new[] { "32", "23", "Son iguales" }, 0),
            new Pregunta("¿Cuál número es mayor?", new[] { "99", "100", "Son iguales" }, 1),
            new Pregunta("¿Cuál número es mayor?", new[] { "150", "105", "Son iguales" }, 0),
            
            // Problemas
            new Pregunta("Tengo 8 manzanas y como 3, ¿cuántas me quedan?", new[] { "4", "5", "6" }, 1),
            new Pregunta("Si tengo 12 caramelos y los reparto entre 4 amigos, ¿cuántos le tocan a cada uno?", new[] { "2", "3", "4" }, 1),
            new Pregunta("¿Cuántos dedos hay en 2 manos?", new[] { "8", "9", "10" }, 2),
            new Pregunta("Un tren tiene 6 vagones, ¿cuántas ruedas tiene si cada vagón tiene 4 ruedas?", new[] { "20", "22", "24" }, 2),
            new Pregunta("¿Cuántas patas tienen 3 perros?", new[] { "8", "10", "12" }, 2),
        };
    }

   
    private List<Pregunta> ObtenerPreguntasLetras()
    {
        return new List<Pregunta>
        {
            // Primeras letras
            new Pregunta("¿Cuál es la primera letra de Sol?", new[] { "S", "L", "M" }, 0),
            new Pregunta("¿Cuál es la primera letra de Casa?", new[] { "A", "C", "T" }, 1),
            new Pregunta("¿Cuál es la primera letra de Luna?", new[] { "L", "U", "N" }, 0),
            new Pregunta("¿Cuál es la primera letra de Perro?", new[] { "P", "R", "O" }, 0),
            new Pregunta("¿Cuál es la primera letra de Gato?", new[] { "G", "A", "T" }, 0),
            new Pregunta("¿Cuál es la primera letra de Ratón?", new[] { "R", "A", "T" }, 0),
            new Pregunta("¿Cuál es la primera letra de Elefante?", new[] { "E", "L", "F" }, 0),
            new Pregunta("¿Cuál es la primera letra de Manzana?", new[] { "M", "A", "Z" }, 0),
            new Pregunta("¿Cuál es la primera letra de Jirafa?", new[] { "J", "I", "R" }, 0),
            new Pregunta("¿Cuál es la primera letra de Tortuga?", new[] { "T", "O", "R" }, 0),
            
            // Últimas letras
            new Pregunta("¿Cuál es la última letra de 'Pan'?", new[] { "P", "A", "N" }, 2),
            new Pregunta("¿Cuál es la última letra de 'Sol'?", new[] { "S", "O", "L" }, 2),
            new Pregunta("¿Cuál es la última letra de 'Mar'?", new[] { "M", "A", "R" }, 2),
            new Pregunta("¿Cuál es la última letra de 'Luz'?", new[] { "L", "U", "Z" }, 2),
            new Pregunta("¿Cuál es la última letra de 'Día'?", new[] { "D", "A", "Í" }, 1),
            new Pregunta("¿Cuál es la última letra de 'Cielo'?", new[] { "O", "L", "E" }, 0),
            new Pregunta("¿Cuál es la última letra de 'Río'?", new[] { "R", "Í", "O" }, 2),
            new Pregunta("¿Cuál es la última letra de 'Flor'?", new[] { "F", "L", "R" }, 2),
            new Pregunta("¿Cuál es la última letra de 'Montaña'?", new[] { "A", "Ñ", "N" }, 1),
            new Pregunta("¿Cuál es la última letra de 'Jardín'?", new[] { "N", "Í", "J" }, 0),
            
            // Vocales y sílabas
            new Pregunta("¿Cuántas vocales tiene 'Perro'?", new[] { "1", "2", "3" }, 1),
            new Pregunta("¿Cuántas vocales tiene 'Gato'?", new[] { "1", "2", "3" }, 1),
            new Pregunta("¿Cuántas vocales tiene 'Sol'?", new[] { "1", "2", "3" }, 0),
            new Pregunta("¿Cuántas vocales tiene 'Casa'?", new[] { "1", "2", "3" }, 1),
            new Pregunta("¿Cuántas vocales tiene 'Luna'?", new[] { "1", "2", "3" }, 1),
            new Pregunta("¿Cuántas sílabas tiene 'Mariposa'?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuántas sílabas tiene 'Casa'?", new[] { "1", "2", "3" }, 1),
            new Pregunta("¿Cuántas sílabas tiene 'Perro'?", new[] { "1", "2", "3" }, 1),
            new Pregunta("¿Cuántas sílabas tiene 'Elefante'?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuántas sílabas tiene 'Jirafa'?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuántas sílabas tiene 'Sol'?", new[] { "1", "2", "3" }, 0),
            new Pregunta("¿Cuántas sílabas tiene 'Montaña'?", new[] { "2", "3", "4" }, 2),
            new Pregunta("¿Cuántas sílabas tiene 'Jardín'?", new[] { "1", "2", "3" }, 1),
            
            // Palabras específicas
            new Pregunta("¿Qué palabra empieza con 'M'?", new[] { "Mesa", "Silla", "Taza" }, 0),
            new Pregunta("¿Qué palabra empieza con 'P'?", new[] { "Mesa", "Perro", "Gato" }, 1),
            new Pregunta("¿Qué palabra empieza con 'G'?", new[] { "Gato", "Silla", "Mesa" }, 0),
            new Pregunta("¿Qué palabra empieza con 'R'?", new[] { "Sol", "Ratón", "Gato" }, 1),
            new Pregunta("¿Qué palabra empieza con 'T'?", new[] { "Taza", "Mesa", "Perro" }, 0),
            new Pregunta("¿Qué palabra empieza con 'L'?", new[] { "Luna", "Sol", "Mar" }, 0),
            
            // Rimas
            new Pregunta("¿Qué palabra rima con 'Gato'?", new[] { "Perro", "Pato", "Sol" }, 1),
            new Pregunta("¿Qué palabra rima con 'Sol'?", new[] { "Mar", "Col", "Luz" }, 1),
            new Pregunta("¿Qué palabra rima con 'Flor'?", new[] { "Mar", "Color", "Sol" }, 1),
            new Pregunta("¿Qué palabra rima con 'Casa'?", new[] { "Taza", "Perro", "Silla" }, 0),
            
            // Abecedario
            new Pregunta("¿Cuál es la primera vocal del abecedario?", new[] { "A", "E", "I" }, 0),
            new Pregunta("¿Cuál es la última vocal del abecedario?", new[] { "O", "U", "Y" }, 1),
            new Pregunta("¿Cuántas vocales hay en total?", new[] { "3", "4", "5" }, 2),
        };
    }

  
    private List<Pregunta> ObtenerPreguntasAnimales()
    {
        return new List<Pregunta>
        {
            
            new Pregunta("¿Qué animal dice miau?", new[] { "Perro", "Gato", "Vaca" }, 1),
            new Pregunta("¿Qué animal dice guau?", new[] { "Perro", "Gato", "Pato" }, 0),
            new Pregunta("¿Qué animal dice mu?", new[] { "Perro", "Gato", "Vaca" }, 2),
            new Pregunta("¿Qué animal dice cuá-cuá?", new[] { "Pato", "Gallina", "Cerdo" }, 0),
            new Pregunta("¿Qué animal dice pío-pío?", new[] { "Gallina", "Pollo", "Pato" }, 1),
            new Pregunta("¿Qué animal dice oink-oink?", new[] { "Vaca", "Cerdo", "Oveja" }, 1),
            new Pregunta("¿Qué animal dice bee-bee?", new[] { "Vaca", "Oveja", "Caballo" }, 1),
            
            
            new Pregunta("¿Cuál de estos animales vuela?", new[] { "Pez", "Águila", "Vaca" }, 1),
            new Pregunta("¿Cuál de estos animales vuela?", new[] { "Perro", "Murciélago", "Gato" }, 1),
            new Pregunta("¿Cuál de estos animales vuela?", new[] { "Mariposa", "Conejo", "Tortuga" }, 0),
            new Pregunta("¿Cuál de estos animales vuela?", new[] { "Pingüino", "Águila", "Avestruz" }, 1),
            new Pregunta("¿Cuál de estos animales NO vuela?", new[] { "Golondrina", "Colibrí", "Pingüino" }, 2),
            
            
            new Pregunta("¿Qué animal vive en el agua?", new[] { "León", "Pez", "Perro" }, 1),
            new Pregunta("¿Qué animal vive en el agua?", new[] { "Delfín", "Elefante", "Jirafa" }, 0),
            new Pregunta("¿Qué animal vive en el agua?", new[] { "Tiburón", "Cebra", "León" }, 0),
            new Pregunta("¿Qué animal vive en el agua?", new[] { "Ballena", "Rinoceronte", "Oso" }, 0),
            new Pregunta("¿Qué animal vive en el agua?", new[] { "Cocodrilo", "Camello", "Loro" }, 0),
            
            
            new Pregunta("¿Cuál es el rey de la selva?", new[] { "León", "Ratón", "Gato" }, 0),
            new Pregunta("¿Qué animal tiene el cuello más largo?", new[] { "Elefante", "Jirafa", "Cebra" }, 1),
            new Pregunta("¿Qué animal da leche?", new[] { "Vaca", "Gallina", "Pato" }, 0),
            new Pregunta("¿Qué animal tiene rayas?", new[] { "León", "Cebra", "Oso" }, 1),
            new Pregunta("¿Cuál de estos animales salta muy alto?", new[] { "Tortuga", "Canguro", "Vaca" }, 1),
            new Pregunta("¿Qué animal tiene cola larga?", new[] { "Conejo", "Mono", "Oveja" }, 1),
            new Pregunta("¿Qué animal tiene alas?", new[] { "Perro", "Gato", "Loro" }, 2),
            new Pregunta("¿Qué animal tiene escamas?", new[] { "Pez", "Perro", "Gato" }, 0),
            new Pregunta("¿Qué animal tiene plumas?", new[] { "Pez", "Gallina", "Gato" }, 1),
            new Pregunta("¿Qué animal tiene trompa?", new[] { "Jirafa", "Elefante", "Hipopótamo" }, 1),
            
            
            new Pregunta("¿Cuál de estos animales pone huevos?", new[] { "Perro", "Gallina", "Gato" }, 1),
            new Pregunta("¿Cuál de estos animales pone huevos?", new[] { "Vaca", "Pato", "Caballo" }, 1),
            new Pregunta("¿Cuál de estos animales pone huevos?", new[] { "Tortuga", "Conejo", "Perro" }, 0),
            new Pregunta("¿Cuál de estos animales pone huevos?", new[] { "Avestruz", "Oveja", "Cerdo" }, 0),
            
            // Hábitats
            new Pregunta("¿Dónde vive el pez?", new[] { "En el agua", "En la tierra", "En el cielo" }, 0),
            new Pregunta("¿Dónde vive el águila?", new[] { "En el agua", "En la tierra", "En el cielo" }, 2),
            new Pregunta("¿Dónde vive el león?", new[] { "En el agua", "En la tierra", "En el cielo" }, 1),
            new Pregunta("¿Dónde vive el delfín?", new[] { "En el agua", "En la tierra", "En el cielo" }, 0),
            
            // Tamaños
            new Pregunta("¿Cuál es el animal más grande?", new[] { "Elefante", "Ballena", "Jirafa" }, 1),
            new Pregunta("¿Cuál es el animal más rápido?", new[] { "Guepardo", "León", "Cebra" }, 0),
            new Pregunta("¿Cuál es el animal más alto?", new[] { "Elefante", "Jirafa", "Rinoceronte" }, 1),
            
            // Alimentación
            new Pregunta("¿Qué animal come carne?", new[] { "Tigre", "Vaca", "Oveja" }, 0),
            new Pregunta("¿Qué animal come hierba?", new[] { "León", "Cebra", "Águila" }, 1),
            new Pregunta("¿Qué animal come frutas?", new[] { "Mono", "Tiburón", "Águila" }, 0),
        };
    }

    private async void MostrarPregunta()
    {
        ResultadoLabel.Text = string.Empty;
        SiguienteButton.IsVisible = false;
        Respuesta1.IsVisible = Respuesta2.IsVisible = Respuesta3.IsVisible = true;

        if (preguntaActual >= preguntas.Count)
        {
            PreguntaLabel.Text = puntos == preguntas.Count ? "🎉 Explorador perfecto" : "🏁 Misión completada";
            Respuesta1.IsVisible = Respuesta2.IsVisible = Respuesta3.IsVisible = false;
            ResultadoLabel.TextColor = Color.FromArgb("#0F3D3E");
            ResultadoLabel.Text = $"Puntaje final: {puntos}/{preguntas.Count}";

            if (puntos == preguntas.Count)
            {
                var stream = GeneradorSonido.SonidoVictoria();
                audioManager.CreatePlayer(stream).Play();
            }
            return;
        }

        var pregunta = preguntas[preguntaActual];
        PreguntaLabel.Text = pregunta.Texto;
        PuntosLabel.Text = $"Puntos: {puntos}";
        PreguntaLabel.Text = $"{preguntaActual + 1}/{preguntas.Count} - {pregunta.Texto}";

        Respuesta1.Text = pregunta.Respuestas[0];
        Respuesta2.Text = pregunta.Respuestas[1];
        Respuesta3.Text = pregunta.Respuestas[2];

        TarjetaPregunta.Opacity = 0;
        TarjetaPregunta.TranslationY = 25;
        await Task.WhenAll(
            TarjetaPregunta.FadeTo(1, 280, Easing.CubicOut),
            TarjetaPregunta.TranslateTo(0, 0, 280, Easing.CubicOut)
        );
    }

    private async void Respuesta_Clicked(object sender, EventArgs e)
    {
        var boton = (Button)sender;
        Respuesta1.IsEnabled = Respuesta2.IsEnabled = Respuesta3.IsEnabled = false;

        await boton.ScaleTo(0.93, 70, Easing.CubicOut);
        await boton.ScaleTo(1, 90, Easing.SpringOut);

        int seleccionada = boton == Respuesta1 ? 0 : boton == Respuesta2 ? 1 : 2;
        var pregunta = preguntas[preguntaActual];

        if (seleccionada == pregunta.RespuestaCorrecta)
        {
            puntos++;
            ResultadoLabel.Text = "✅ Correcto";
            ResultadoLabel.TextColor = Color.FromArgb("#6B9B5E");

            var stream = GeneradorSonido.SonidoAcierto();
            audioManager.CreatePlayer(stream).Play();

            await ResultadoLabel.ScaleTo(1.2, 120, Easing.CubicOut);
            await ResultadoLabel.ScaleTo(1, 120, Easing.CubicIn);
        }
        else
        {
            ResultadoLabel.Text = "❌ Incorrecto";
            ResultadoLabel.TextColor = Color.FromArgb("#E85D4D");

            var stream = GeneradorSonido.SonidoFallo();
            audioManager.CreatePlayer(stream).Play();

            await Sacudir(TarjetaPregunta);
        }

        preguntaActual++;
        ActualizarSendero();

        Respuesta1.IsEnabled = Respuesta2.IsEnabled = Respuesta3.IsEnabled = true;
        SiguienteButton.IsVisible = true;
    }

    private async Task Sacudir(VisualElement elemento)
    {
        await elemento.TranslateTo(-8, 0, 40);
        await elemento.TranslateTo(8, 0, 40);
        await elemento.TranslateTo(-6, 0, 40);
        await elemento.TranslateTo(0, 0, 40);
    }

    private void Siguiente_Clicked(object sender, EventArgs e) => MostrarPregunta();
}