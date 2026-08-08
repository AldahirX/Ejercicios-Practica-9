using Microsoft.Maui.Graphics;

namespace Exploradores;

public class IconDrawable : IDrawable
{
    public enum Tipo { Cruz, Documento, Huella }
    public Tipo TipoIcono { get; set; }
    public Color Color { get; set; } = Colors.White;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.StrokeColor = Color;
        canvas.FillColor = Color;
        canvas.StrokeSize = 4;

        float cx = dirtyRect.Width / 2;
        float cy = dirtyRect.Height / 2;

        switch (TipoIcono)
        {
            case Tipo.Cruz:
                float largo = dirtyRect.Width * 0.32f;
                float grueso = dirtyRect.Width * 0.14f;
                canvas.FillRoundedRectangle(cx - grueso / 2, cy - largo, grueso, largo * 2, grueso / 2);
                canvas.FillRoundedRectangle(cx - largo, cy - grueso / 2, largo * 2, grueso, grueso / 2);
                break;

            case Tipo.Documento:
                float w = dirtyRect.Width * 0.55f;
                float h = dirtyRect.Height * 0.65f;
                float x = cx - w / 2;
                float y = cy - h / 2;
                canvas.DrawRoundedRectangle(x, y, w, h, 6);
                for (int i = 0; i < 3; i++)
                {
                    float lineaY = y + h * 0.28f + i * h * 0.22f;
                    canvas.DrawLine(x + w * 0.18f, lineaY, x + w * 0.82f, lineaY);
                }
                break;

            case Tipo.Huella:
                float padW = dirtyRect.Width * 0.34f;
                float padH = dirtyRect.Height * 0.28f;
                canvas.FillEllipse(cx - padW / 2, cy - padH / 2 + dirtyRect.Height * 0.12f, padW, padH);

                float dedo = dirtyRect.Width * 0.13f;
                canvas.FillEllipse(cx - dedo * 2.1f, cy - dirtyRect.Height * 0.28f, dedo, dedo * 1.2f);
                canvas.FillEllipse(cx - dedo * 0.6f, cy - dirtyRect.Height * 0.36f, dedo, dedo * 1.2f);
                canvas.FillEllipse(cx + dedo * 0.9f, cy - dirtyRect.Height * 0.34f, dedo, dedo * 1.2f);
                canvas.FillEllipse(cx + dedo * 2.2f, cy - dirtyRect.Height * 0.22f, dedo, dedo * 1.2f);
                break;
        }
    }
}


public class BrujulaDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float cx = dirtyRect.Width / 2;
        float cy = dirtyRect.Height / 2;
        float radio = Math.Min(cx, cy) - 4;

        canvas.StrokeColor = Color.FromArgb("#0F3D3E");
        canvas.StrokeSize = 3;
        canvas.DrawCircle(cx, cy, radio);

        canvas.StrokeSize = 2;
        for (int i = 0; i < 4; i++)
        {
            double ang = i * (Math.PI / 2);
            float x1 = cx + (float)(Math.Sin(ang) * (radio - 6));
            float y1 = cy - (float)(Math.Cos(ang) * (radio - 6));
            float x2 = cx + (float)(Math.Sin(ang) * radio);
            float y2 = cy - (float)(Math.Cos(ang) * radio);
            canvas.DrawLine(x1, y1, x2, y2);
        }

        canvas.FillColor = Color.FromArgb("#F2A93B");
        var aguja = new PathF();
        aguja.MoveTo(cx, cy - radio * 0.7f);
        aguja.LineTo(cx + radio * 0.16f, cy);
        aguja.LineTo(cx, cy + radio * 0.7f);
        aguja.LineTo(cx - radio * 0.16f, cy);
        aguja.Close();
        canvas.FillPath(aguja);

        canvas.FillColor = Color.FromArgb("#0F3D3E");
        canvas.FillCircle(cx, cy, 4);
    }
}


public static class GeneradorSonido
{
    private static readonly Random _random = new Random();

    private static Stream CrearWav(short[] datos, int sampleRate)
    {
        var ms = new MemoryStream();
        using (var writer = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            int bytesPorMuestra = 2;
            int byteRate = sampleRate * bytesPorMuestra;
            int dataSize = datos.Length * bytesPorMuestra;

            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(sampleRate);
            writer.Write(byteRate);
            writer.Write((short)bytesPorMuestra);
            writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);

            foreach (var muestra in datos)
                writer.Write(muestra);
        }

        ms.Position = 0;
        return ms;
    }

   
    public static Stream SonidoAcierto()
    {
        
        double[] notas = { 523.25, 659.25, 783.99, 1046.50 };
        int duracionNota = 150; 
        int sampleRate = 44100;
        int fadeOut = 50; 

        int muestrasPorNota = (int)(sampleRate * duracionNota / 1000.0);
        int totalMuestras = muestrasPorNota * notas.Length + (int)(sampleRate * fadeOut / 1000.0);
        short[] datos = new short[totalMuestras];
        int indice = 0;

        for (int n = 0; n < notas.Length; n++)
        {
            for (int i = 0; i < muestrasPorNota; i++)
            {
                double t = i / (double)sampleRate;

                
                double ataque = Math.Min(1.0, i / (sampleRate * 0.005));
                double decaimiento = Math.Min(1.0, (muestrasPorNota - i) / (sampleRate * 0.02));
                double envolvente = ataque * decaimiento;

                double valor = Math.Sin(2 * Math.PI * notas[n] * t) * envolvente;
                datos[indice++] = (short)(valor * short.MaxValue * 0.4);
            }
        }

       
        for (int i = 0; i < (int)(sampleRate * fadeOut / 1000.0); i++)
        {
            double t = i / (double)sampleRate;
            double fade = 1.0 - (i / (double)(sampleRate * fadeOut / 1000.0));
            double valor = Math.Sin(2 * Math.PI * notas[notas.Length - 1] * t) * fade * fade;
            datos[indice++] = (short)(valor * short.MaxValue * 0.3);
        }

        return CrearWav(datos, sampleRate);
    }

  
    public static Stream SonidoAciertoVibrato()
    {
        double[] notas = { 587.33, 739.99, 987.77 }; // Re - Fa - Si
        int duracionNota = 180;
        int sampleRate = 44100;
        int pausa = 30;

        int muestrasPorNota = (int)(sampleRate * duracionNota / 1000.0);
        int muestrasPausa = (int)(sampleRate * pausa / 1000.0);
        int totalMuestras = (muestrasPorNota + muestrasPausa) * notas.Length + (int)(sampleRate * 60 / 1000.0);
        short[] datos = new short[totalMuestras];
        int indice = 0;

        for (int n = 0; n < notas.Length; n++)
        {
            
            for (int i = 0; i < muestrasPorNota; i++)
            {
                double t = i / (double)sampleRate;
                double ataque = Math.Min(1.0, i / (sampleRate * 0.008));
                double decaimiento = Math.Min(1.0, (muestrasPorNota - i) / (sampleRate * 0.03));
                double envolvente = ataque * decaimiento;

                
                double vibrato = 5.0 * Math.Sin(2 * Math.PI * 6 * t);
                double frecuencia = notas[n] + vibrato;

                double valor = Math.Sin(2 * Math.PI * frecuencia * t) * envolvente;
                datos[indice++] = (short)(valor * short.MaxValue * 0.4);
            }

            
            if (n < notas.Length - 1)
            {
                for (int i = 0; i < muestrasPausa; i++)
                {
                    datos[indice++] = 0;
                }
            }
        }

        
        int fadeSamples = (int)(sampleRate * 60 / 1000.0);
        for (int i = 0; i < fadeSamples; i++)
        {
            double fade = 1.0 - (i / (double)fadeSamples);
            fade = fade * fade; // Curva más suave
            datos[indice - fadeSamples + i] = (short)(datos[indice - fadeSamples + i] * fade);
        }

        return CrearWav(datos, sampleRate);
    }

    
    public static Stream SonidoFallo()
    {
        
        double[] notas = { 783.99, 659.25, 523.25 };
        int duracionNota = 180; 
        int sampleRate = 44100;
        int pausa = 40;

        int muestrasPorNota = (int)(sampleRate * duracionNota / 1000.0);
        int muestrasPausa = (int)(sampleRate * pausa / 1000.0);
        int totalMuestras = (muestrasPorNota + muestrasPausa) * notas.Length;
        short[] datos = new short[totalMuestras];
        int indice = 0;

        for (int n = 0; n < notas.Length; n++)
        {
            for (int i = 0; i < muestrasPorNota; i++)
            {
                double t = i / (double)sampleRate;
                double ataque = Math.Min(1.0, i / (sampleRate * 0.005));
                double decaimiento = Math.Min(1.0, (muestrasPorNota - i) / (sampleRate * 0.015));
                double envolvente = ataque * decaimiento;

                double valor = Math.Sin(2 * Math.PI * notas[n] * t) * envolvente;
                datos[indice++] = (short)(valor * short.MaxValue * 0.35);
            }

            if (n < notas.Length - 1)
            {
                for (int i = 0; i < muestrasPausa; i++)
                {
                    datos[indice++] = 0;
                }
            }
        }

       
        int fadeSamples = (int)(sampleRate * 50 / 1000.0);
        for (int i = 0; i < fadeSamples; i++)
        {
            double fade = 1.0 - (i / (double)fadeSamples);
            datos[indice - fadeSamples + i] = (short)(datos[indice - fadeSamples + i] * fade);
        }

        return CrearWav(datos, sampleRate);
    }

 
    public static Stream SonidoFalloResbalon()
    {
        int duracionMs = 500;
        int sampleRate = 44100;
        int muestras = (int)(sampleRate * duracionMs / 1000.0);
        short[] datos = new short[muestras];

        double frecuenciaInicial = 600;
        double frecuenciaFinal = 200;

        for (int i = 0; i < muestras; i++)
        {
            double t = i / (double)sampleRate;

            
            double progreso = t / (duracionMs / 1000.0);
            double frecuencia = frecuenciaInicial - (frecuenciaInicial - frecuenciaFinal) * progreso;

            
            double envolvente;
            if (t < 0.04)
                envolvente = t / 0.04;
            else
                envolvente = Math.Exp(-(t - 0.04) * 2.5);

            
            double valor = Math.Sin(2 * Math.PI * frecuencia * t) * 0.6;
            valor += Math.Sin(2 * Math.PI * (frecuencia * 1.5) * t) * 0.15;

            datos[i] = (short)(valor * envolvente * short.MaxValue * 0.35);
        }

        return CrearWav(datos, sampleRate);
    }

    
    public static Stream SonidoVictoria()
    {
        double[] notas = { 523.25, 659.25, 783.99, 1046.50, 1318.51, 1567.98, 2093.00 };
        int duracionNota = 120;
        int sampleRate = 44100;
        int pausa = 20;
        int fadeOut = 80;

        int muestrasPorNota = (int)(sampleRate * duracionNota / 1000.0);
        int muestrasPausa = (int)(sampleRate * pausa / 1000.0);
        int fadeSamples = (int)(sampleRate * fadeOut / 1000.0);
        int totalMuestras = (muestrasPorNota + muestrasPausa) * notas.Length + fadeSamples;
        short[] datos = new short[totalMuestras];
        int indice = 0;

        for (int n = 0; n < notas.Length; n++)
        {
            for (int i = 0; i < muestrasPorNota; i++)
            {
                double t = i / (double)sampleRate;
                double ataque = Math.Min(1.0, i / (sampleRate * 0.003));
                double decaimiento = Math.Min(1.0, (muestrasPorNota - i) / (sampleRate * 0.025));
                double envolvente = ataque * decaimiento;

                double valor = Math.Sin(2 * Math.PI * notas[n] * t) * envolvente;
                datos[indice++] = (short)(valor * short.MaxValue * 0.4);
            }

            if (n < notas.Length - 1)
            {
                for (int i = 0; i < muestrasPausa; i++)
                {
                    datos[indice++] = 0;
                }
            }
        }

        
        for (int i = 0; i < fadeSamples; i++)
        {
            double fade = 1.0 - (i / (double)fadeSamples);
            fade = fade * fade;
            datos[indice - fadeSamples + i] = (short)(datos[indice - fadeSamples + i] * fade);
        }

        return CrearWav(datos, sampleRate);
    }

   
    public static Stream SonidoSeleccion()
    {
        int duracionMs = 150;
        int sampleRate = 44100;
        int muestras = (int)(sampleRate * duracionMs / 1000.0);
        short[] datos = new short[muestras];

        double frecuencia = 880;

        for (int i = 0; i < muestras; i++)
        {
            double t = i / (double)sampleRate;
            double ataque = Math.Min(1.0, i / (sampleRate * 0.005));
            double decaimiento = Math.Min(1.0, (muestras - i) / (sampleRate * 0.015));
            double envolvente = ataque * decaimiento;

            double valor = Math.Sin(2 * Math.PI * frecuencia * t) * envolvente;
            datos[i] = (short)(valor * short.MaxValue * 0.35);
        }

        return CrearWav(datos, sampleRate);
    }
}