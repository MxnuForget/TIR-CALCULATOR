using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraTIR
{
    // Pantalla de bienvenida
    public class FormBienvenida : Form
    {
        private const double DuracionTotal = 2.8;   // segundos
        private const double DuracionAparecer = 0.5;
        private const double DuracionSalir = 0.4;

        private readonly Timer reloj = new Timer();
        private readonly Stopwatch cronometro = new Stopwatch();

        public FormBienvenida()
        {
            Text = "Calculadora de TIR";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 360);
            BackColor = Color.FromArgb(15, 42, 74);
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;      // evita el parpadeo
            KeyPreview = true;
            Opacity = 0;

            reloj.Interval = 15;
            reloj.Tick += reloj_Tick;
            Click += delegate { Close(); };
            KeyDown += delegate { Close(); };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            cronometro.Start();
            reloj.Start();
        }

        private void reloj_Tick(object sender, EventArgs e)
        {
            double t = cronometro.Elapsed.TotalSeconds;

            if (t >= DuracionTotal)
            {
                Close();
                return;
            }

            double aparecer = Math.Min(1.0, t / DuracionAparecer);
            double salir = Math.Min(1.0, (DuracionTotal - t) / DuracionSalir);
            Opacity = Math.Min(aparecer, salir);
            Invalidate();   // vuelve a dibujar
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            double t = cronometro.Elapsed.TotalSeconds;

            Logo.Dibujar(g, new Rectangle(220, 35, 120, 120), (float)((t - 0.3) / 1.2));

            Escribir(g, "Calculadora de TIR", 24F, FontStyle.Bold, Color.White, 170, 48);
            Escribir(g, "Método de Newton-Raphson", 12F, FontStyle.Regular, Color.FromArgb(170, 200, 235), 218, 26);
            Escribir(g, "Emanuel Flores Torrico", 11F, FontStyle.Bold, Color.White, 268, 24);
            Escribir(g, "Álgebra II · Unifranz Cochabamba", 10F, FontStyle.Regular, Color.FromArgb(190, 210, 235), 292, 22);

            // Barra de carga
            int ancho = (int)(ClientSize.Width * Math.Min(1.0, t / (DuracionTotal - DuracionSalir)));
            using (SolidBrush azul = new SolidBrush(Color.FromArgb(30, 136, 229)))
            {
                g.FillRectangle(azul, 0, ClientSize.Height - 6, ancho, 6);
            }
        }

        private void Escribir(Graphics g, string texto, float tamano, FontStyle estilo, Color color, int y, int alto)
        {
            using (Font fuente = new Font("Segoe UI", tamano, estilo))
            {
                TextRenderer.DrawText(g, texto, fuente, new Rectangle(0, y, ClientSize.Width, alto), color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            reloj.Stop();
            reloj.Dispose();
            base.OnFormClosed(e);
        }
    }
}
