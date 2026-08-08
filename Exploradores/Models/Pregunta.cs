namespace Exploradores.Models;

public class Pregunta
{
    public string Texto { get; set; }

    public string[] Respuestas { get; set; }

    public int RespuestaCorrecta { get; set; }


    public Pregunta(
        string texto,
        string[] respuestas,
        int correcta)
    {
        Texto = texto;
        Respuestas = respuestas;
        RespuestaCorrecta = correcta;
    }
}