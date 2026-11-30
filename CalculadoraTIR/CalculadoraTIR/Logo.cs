using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CalculadoraTIR
{
    // Dibuja el logo
    public static class Logo
    {
        // progreso: de 0 a 1
        public static void Dibujar(Graphics g, Rectangle area, float progreso)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float lado = area.Width;

            // Fondo
            using (SolidBrush fondo = new SolidBrush(Color.FromArgb(30, 136, 229)))
            {
                g.FillEllipse(fondo, area);
            }

            // Eje VAN = 0
            float ejeY = area.Top + lado * 0.56f;
            using (Pen eje = new Pen(Color.FromArgb(190, 255, 255, 255), lado * 0.025f))
            {
                g.DrawLine(eje, area.Left + lado * 0.16f, ejeY, area.Left + lado * 0.84f, ejeY);
            }

            // Curva
            int total = 40;
            int visibles = (int)(total * Math.Min(1f, progreso));
            if (visibles >= 1)
            {
                PointF[] puntos = new PointF[visibles + 1];
                for (int i = 0; i <= visibles; i++)
                {
                    float t = (float)i / total;
                    float x = area.Left + lado * (0.20f + 0.60f * t);
                    float y = area.Top + lado * (0.20f + 0.56f * (1f - (1f - t) * (1f - t)));
                    puntos[i] = new PointF(x, y);
                }
                using (Pen curva = new Pen(Color.White, lado * 0.065f))
                {
                    curva.StartCap = LineCap.Round;
                    curva.EndCap = LineCap.Round;
                    g.DrawLines(curva, puntos);
                }
            }

            // Punto de la TIR
            if (progreso >= 0.65f)
            {
                // Posición del corte
                float t = 1f - (float)Math.Sqrt(1.0 - (0.56 - 0.20) / 0.56);
                float x = area.Left + lado * (0.20f + 0.60f * t);
                float radio = lado * 0.085f;
                using (SolidBrush rojo = new SolidBrush(Color.FromArgb(229, 57, 53)))
                using (Pen borde = new Pen(Color.White, lado * 0.025f))
                {
                    g.FillEllipse(rojo, x - radio, ejeY - radio, radio * 2, radio * 2);
                    g.DrawEllipse(borde, x - radio, ejeY - radio, radio * 2, radio * 2);
                }
            }
        }
    }
}
