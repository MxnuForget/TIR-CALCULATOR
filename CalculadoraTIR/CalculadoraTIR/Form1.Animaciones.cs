using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CalculadoraTIR
{
    // Animaciones del resultado y del método
    public partial class Form1
    {
        // Último cálculo
        private ResultadoTIR ultimoResultado;
        private double[] ultimosFlujos;
        private double ultimoCosto;

        // Animación del resultado
        private const double SegundosCurva = 1.2;
        private const double SegundosVeredicto = 0.5;

        private readonly Timer relojResultado = new Timer();
        private readonly Stopwatch tiempoResultado = new Stopwatch();
        private readonly List<DataPoint> puntosCurva = new List<DataPoint>();
        private double tirFinal;
        private Color fondoFinal;
        private string tituloFinal;
        private string detalleFinal;

        // Animación del método
        private const double SegundosPaso = 1.8;
        private const double SegundosPausa = 0.9;

        private readonly Timer relojMetodo = new Timer();
        private readonly Stopwatch tiempoPaso = new Stopwatch();
        private int pasoActual = -1;          // -1 = curva normal
        private bool reproduccionContinua;

        private void PrepararAnimaciones()
        {
            relojResultado.Interval = 30;
            relojResultado.Tick += relojResultado_Tick;
            relojMetodo.Interval = 30;
            relojMetodo.Tick += relojMetodo_Tick;

            FormClosed += delegate
            {
                relojResultado.Stop();
                relojMetodo.Stop();
            };
        }

        private void GuardarCalculo(ResultadoTIR res, double[] flujos, double costoOp)
        {
            ultimoResultado = res;
            ultimosFlujos = flujos;
            ultimoCosto = costoOp;
            btnMetodo.Enabled = true;
            btnPaso.Enabled = true;
            btnCurva.Enabled = true;
            lblExplicacion.Text = "Presiona \"Ver método\" para ver cómo Newton-Raphson encuentra la TIR paso a paso.";
        }

        // Detiene las animaciones
        private void DetenerAnimaciones()
        {
            relojResultado.Stop();
            relojMetodo.Stop();
            puntosCurva.Clear();
            ultimoResultado = null;
            pasoActual = -1;
            btnMetodo.Text = "▶  Ver método";
            btnMetodo.Enabled = false;
            btnPaso.Enabled = false;
            btnCurva.Enabled = false;
            lblExplicacion.Text = "Calcula la TIR y presiona \"Ver método\" para ver Newton-Raphson paso a paso.";
        }

        // Animación del resultado
        private void AnimarResultado(double tirPct, Color fondo, string titulo, string detalle)
        {
            tirFinal = tirPct;
            fondoFinal = fondo;
            tituloFinal = titulo;
            detalleFinal = detalle;

            // Fija el eje Y
            ChartArea area = chartVAN.ChartAreas[0];
            if (area.AxisY.Maximum > area.AxisY.Minimum)
            {
                FijarEje(area.AxisY, area.AxisY.Minimum, area.AxisY.Maximum);
            }

            // Guarda la curva y oculta los puntos
            puntosCurva.Clear();
            foreach (DataPoint p in chartVAN.Series["VAN(r)"].Points)
            {
                puntosCurva.Add(p);
            }
            chartVAN.Series["VAN(r)"].Points.Clear();
            chartVAN.Series["TIR"].Enabled = false;
            chartVAN.Series["Costo de oportunidad"].Enabled = false;

            lblTIR.ForeColor = ColAzul;
            PonerVeredicto(ColNeutro, ColGris, "Calculando...", "");

            tiempoResultado.Restart();
            relojResultado.Start();
        }

        private void relojResultado_Tick(object sender, EventArgs e)
        {
            double t = tiempoResultado.Elapsed.TotalSeconds;
            double avance = Math.Min(1.0, t / SegundosCurva);
            double suave = 1 - Math.Pow(1 - avance, 3);   // efecto suave

            // Dibuja la curva poco a poco
            Series curva = chartVAN.Series["VAN(r)"];
            int visibles = (int)(puntosCurva.Count * avance);
            while (curva.Points.Count < visibles)
            {
                curva.Points.Add(puntosCurva[curva.Points.Count]);
            }

            lblTIR.Text = (tirFinal * suave).ToString("0.0000", Inv) + " %";

            if (avance < 1.0) return;

            // Muestra los puntos y el veredicto
            chartVAN.Series["TIR"].Enabled = true;
            chartVAN.Series["Costo de oportunidad"].Enabled = true;
            lblTIR.Text = tirFinal.ToString("0.0000", Inv) + " %";

            double mezcla = Math.Min(1.0, (t - SegundosCurva) / SegundosVeredicto);
            PonerVeredicto(MezclarColor(ColNeutro, fondoFinal, mezcla), Color.White, tituloFinal, detalleFinal);

            if (mezcla >= 1.0)
            {
                relojResultado.Stop();
            }
        }

        // Termina la animación de golpe
        private void TerminarAnimacionResultado()
        {
            if (!relojResultado.Enabled) return;
            relojResultado.Stop();
            lblTIR.Text = tirFinal.ToString("0.0000", Inv) + " %";
            PonerVeredicto(fondoFinal, Color.White, tituloFinal, detalleFinal);
        }

        private static Color MezclarColor(Color a, Color b, double t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        // Método de Newton-Raphson paso a paso
        private void btnMetodo_Click(object sender, EventArgs e)
        {
            if (reproduccionContinua && relojMetodo.Enabled)
            {
                // Pausar
                relojMetodo.Stop();
                tiempoPaso.Stop();
                btnMetodo.Text = "▶  Continuar";
                return;
            }

            bool estabaEnPausa = btnMetodo.Text.EndsWith("Continuar");
            if (!estabaEnPausa)
            {
                if (!PuedeAnimarMetodo()) return;
                pasoActual = 0;
                tiempoPaso.Reset();
            }

            reproduccionContinua = true;
            btnMetodo.Text = "❚❚  Pausar";
            tiempoPaso.Start();
            relojMetodo.Start();
        }

        private void btnPaso_Click(object sender, EventArgs e)
        {
            if (!PuedeAnimarMetodo()) return;

            // Avanza una iteración
            pasoActual = (pasoActual + 1) % ultimoResultado.Iteraciones.Count;
            reproduccionContinua = false;
            btnMetodo.Text = "▶  Ver método";
            tiempoPaso.Restart();
            relojMetodo.Start();
        }

        private void btnCurva_Click(object sender, EventArgs e)
        {
            relojResultado.Stop();
            relojMetodo.Stop();
            pasoActual = -1;
            btnMetodo.Text = "▶  Ver método";
            lblExplicacion.Text = "Curva completa del VAN. Presiona \"Ver método\" para repetir la animación.";

            GraficarFuncionVAN(ultimosFlujos, ultimoResultado.TIR, ultimoCosto);
            lblTIR.Text = (ultimoResultado.TIR * 100.0).ToString("0.0000", Inv) + " %";
            PonerVeredicto(fondoFinal, Color.White, tituloFinal, detalleFinal);
        }

        // Revisa que los valores no sean muy grandes
        private bool PuedeAnimarMetodo()
        {
            if (ultimoResultado == null) return false;

            foreach (IteracionTIR it in ultimoResultado.Iteraciones)
            {
                if (Math.Abs(it.ValorVAN) > 1e20 || Math.Abs(it.RNuevo) > 1e6)
                {
                    lblExplicacion.Text = "Los valores son demasiado grandes para dibujarlos. Prueba con un r0 más cercano a la TIR.";
                    return false;
                }
            }
            TerminarAnimacionResultado();
            return true;
        }

        private void relojMetodo_Tick(object sender, EventArgs e)
        {
            double t = tiempoPaso.Elapsed.TotalSeconds;
            DibujarPaso(pasoActual, Math.Min(1.0, t / SegundosPaso));

            if (t < SegundosPaso) return;

            if (!reproduccionContinua)
            {
                relojMetodo.Stop();
            }
            else if (t >= SegundosPaso + SegundosPausa)
            {
                if (pasoActual < ultimoResultado.Iteraciones.Count - 1)
                {
                    pasoActual++;
                    tiempoPaso.Restart();
                }
                else
                {
                    relojMetodo.Stop();
                    reproduccionContinua = false;
                    btnMetodo.Text = "▶  Ver método";
                }
            }
        }

        // Dibuja la iteración k
        private void DibujarPaso(int k, double avance)
        {
            List<IteracionTIR> iteraciones = ultimoResultado.Iteraciones;
            IteracionTIR actual = iteraciones[k];

            // Rango del gráfico
            double rmin = actual.R;
            double rmax = actual.R;
            double vmin = 0;
            double vmax = 0;
            foreach (IteracionTIR it in iteraciones)
            {
                rmin = Math.Min(rmin, Math.Min(it.R, it.RNuevo));
                rmax = Math.Max(rmax, Math.Max(it.R, it.RNuevo));
                vmin = Math.Min(vmin, it.ValorVAN);
                vmax = Math.Max(vmax, it.ValorVAN);
            }
            double margenR = Math.Max((rmax - rmin) * 0.25, 0.02);
            rmin = Math.Max(-0.995, rmin - margenR);
            rmax = rmax + margenR;

            double alto = Math.Max(vmax - vmin, 1e-6);
            vmin = Math.Min(vmin, Math.Max(SolverNewtonRaphson.VAN(ultimosFlujos, rmax), vmin - alto * 0.5));
            vmin -= alto * 0.12;
            vmax += alto * 0.20;

            LimpiarGrafico();
            FijarEje(chartVAN.ChartAreas[0].AxisX, rmin * 100.0, rmax * 100.0);
            FijarEje(chartVAN.ChartAreas[0].AxisY, vmin, vmax);

            // Curva y línea VAN = 0
            Series curva = CrearLinea("VAN(r)", ColAzul, 3);
            for (int i = 0; i <= 150; i++)
            {
                double r = rmin + (rmax - rmin) * i / 150;
                double van = SolverNewtonRaphson.VAN(ultimosFlujos, r);
                if (van >= vmin && van <= vmax)
                {
                    curva.Points.AddXY(r * 100.0, van);
                }
            }
            chartVAN.Series.Add(curva);

            Series cero = CrearLinea("VAN = 0", ColGris, 1);
            cero.BorderDashStyle = ChartDashStyle.Dash;
            cero.Points.AddXY(rmin * 100.0, 0);
            cero.Points.AddXY(rmax * 100.0, 0);
            chartVAN.Series.Add(cero);

            // Tangentes anteriores
            for (int i = 0; i < k; i++)
            {
                Series anterior = CrearLinea("anterior" + i, Color.FromArgb(80, ColNaranja), 1);
                anterior.IsVisibleInLegend = false;
                anterior.Points.AddXY(iteraciones[i].R * 100.0, iteraciones[i].ValorVAN);
                anterior.Points.AddXY(iteraciones[i].RNuevo * 100.0, 0);
                chartVAN.Series.Add(anterior);
            }

            // Línea vertical
            Series vertical = CrearLinea("vertical", ColGris, 1);
            vertical.IsVisibleInLegend = false;
            vertical.BorderDashStyle = ChartDashStyle.Dot;
            double subida = Math.Min(1.0, avance / 0.25);
            vertical.Points.AddXY(actual.R * 100.0, 0);
            vertical.Points.AddXY(actual.R * 100.0, actual.ValorVAN * subida);
            chartVAN.Series.Add(vertical);

            // Recta tangente
            Series tangente = CrearLinea("Recta tangente", ColNaranja, 3);
            double recorrido = Math.Max(0.0, Math.Min(1.0, (avance - 0.25) / 0.55));
            double finR = actual.R + (actual.RNuevo - actual.R) * recorrido;
            double finVan = actual.ValorVAN * (1 - recorrido);
            tangente.Points.AddXY(actual.R * 100.0, actual.ValorVAN);
            tangente.Points.AddXY(finR * 100.0, finVan);
            chartVAN.Series.Add(tangente);

            if (avance >= 0.25)
            {
                Series punto = CrearPunto("Punto (r, VAN)", ColAzulOscuro, MarkerStyle.Circle, 11);
                punto.Points.AddXY(actual.R * 100.0, actual.ValorVAN);
                chartVAN.Series.Add(punto);
            }

            // Punto r nuevo
            if (avance >= 0.80)
            {
                Series nuevo = CrearPunto("r nuevo", ColRojo, MarkerStyle.Circle, 13);
                nuevo.Font = FuenteEtiquetaGrafico;
                int idx = nuevo.Points.AddXY(actual.RNuevo * 100.0, 0);
                nuevo.Points[idx].Label = "r nuevo = " + (actual.RNuevo * 100.0).ToString("0.0000", Inv) + " %";
                nuevo.Points[idx].LabelForeColor = ColRojo;
                chartVAN.Series.Add(nuevo);
            }

            // Explicación y fila de la tabla
            string texto = string.Format(Inv,
                "Iteración {0} de {1}:   r = {2:0.000000}    VAN(r) = {3:0.0000}    VAN'(r) = {4:0.0000}\n" +
                "r nuevo = r − VAN(r) / VAN'(r) = {5:0.000000}",
                actual.Numero, iteraciones.Count, actual.R, actual.ValorVAN, actual.DerivadaVAN, actual.RNuevo);

            if (k == iteraciones.Count - 1)
            {
                texto += "    →  el cambio es menor que 0.000001: ¡esta es la TIR!";
            }
            lblExplicacion.Text = texto;

            if (k < dgvIteraciones.Rows.Count && !dgvIteraciones.Rows[k].Selected)
            {
                dgvIteraciones.CurrentCell = dgvIteraciones.Rows[k].Cells[0];
                dgvIteraciones.Rows[k].Selected = true;
            }
        }
    }
}
