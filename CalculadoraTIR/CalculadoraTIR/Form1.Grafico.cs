using System;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace CalculadoraTIR
{
    // Gráfico del VAN
    public partial class Form1
    {
        private static readonly Font FuenteEtiquetaGrafico = new Font("Segoe UI", 9F, FontStyle.Bold);

        private Chart CrearGrafico()
        {
            Chart c = new Chart();
            c.Dock = System.Windows.Forms.DockStyle.Top;
            c.Height = 340;
            c.BackColor = Color.White;

            ChartArea area = new ChartArea("area");
            area.BackColor = Color.White;
            area.AxisX.Title = "Tasa de descuento r (%)";
            area.AxisY.Title = "VAN";
            area.AxisX.TitleFont = FuenteEtiquetaGrafico;
            area.AxisY.TitleFont = FuenteEtiquetaGrafico;
            area.AxisX.TitleForeColor = ColTexto;
            area.AxisY.TitleForeColor = ColTexto;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(232, 236, 242);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 236, 242);
            area.AxisX.LabelStyle.Format = "0.##";
            area.AxisY.LabelStyle.Format = "#,0.##";
            c.ChartAreas.Add(area);

            Legend leyenda = new Legend("leyenda");
            leyenda.Docking = Docking.Top;
            leyenda.Alignment = StringAlignment.Center;
            leyenda.Font = new Font("Segoe UI", 9F);
            c.Legends.Add(leyenda);
            return c;
        }

        // Limpia el gráfico
        private void LimpiarGrafico()
        {
            chartVAN.Series.Clear();
            ChartArea area = chartVAN.ChartAreas[0];
            foreach (Axis eje in new Axis[] { area.AxisX, area.AxisY })
            {
                eje.Minimum = double.NaN;
                eje.Maximum = double.NaN;
                eje.Interval = 0;
            }
        }

        // Pone números redondos en el eje
        private static void FijarEje(Axis eje, double minimo, double maximo)
        {
            double bruto = (maximo - minimo) / 8.0;
            double magnitud = Math.Pow(10, Math.Floor(Math.Log10(bruto)));
            double n = bruto / magnitud;
            double paso = (n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10) * magnitud;

            eje.Minimum = Math.Floor(minimo / paso) * paso;
            eje.Maximum = Math.Ceiling(maximo / paso) * paso;
            eje.Interval = paso;
        }

        private static Series CrearLinea(string nombre, Color color, int grosor)
        {
            Series s = new Series(nombre);
            s.ChartType = SeriesChartType.Line;
            s.Color = color;
            s.BorderWidth = grosor;
            return s;
        }

        private static Series CrearPunto(string nombre, Color color, MarkerStyle forma, int tamano)
        {
            Series s = new Series(nombre);
            s.ChartType = SeriesChartType.Point;
            s.MarkerStyle = forma;
            s.MarkerSize = tamano;
            s.MarkerColor = color;
            s.Color = color;
            return s;
        }

        private void GraficarFuncionVAN(double[] flujos, double? tir, double costoOp)
        {
            LimpiarGrafico();

            double rmin;
            double rmax;

            if (tir.HasValue)
            {
                // Rango que incluye la TIR y el costo
                double menorTasa = Math.Min(tir.Value, costoOp);
                double piso = Math.Min(-0.5, (menorTasa - 1.0) / 2.0);
                rmin = Math.Max(piso, Math.Min(0.0, Math.Min(tir.Value - 0.2, costoOp)));
                rmax = Math.Max(0.5, Math.Max(tir.Value * 2.0, costoOp * 1.5));
            }
            else
            {
                rmin = Math.Min(0.0, costoOp);
                rmax = Math.Max(0.5, costoOp * 2.0);
            }

            // Evita valores muy grandes
            double limite = 2.0 * SumaAbsoluta(flujos);

            // Curva VAN(r)
            Series curva = CrearLinea("VAN(r)", ColAzul, 3);
            int pasos = 120;
            for (int i = 0; i <= pasos; i++)
            {
                double r = rmin + (rmax - rmin) * i / pasos;
                double van = SolverNewtonRaphson.VAN(flujos, r);
                if (Math.Abs(van) <= limite)
                {
                    curva.Points.AddXY(Math.Round(r * 100.0, 4), van);
                }
            }
            chartVAN.Series.Add(curva);

            // Línea VAN = 0
            Series cero = CrearLinea("VAN = 0", ColGris, 1);
            cero.BorderDashStyle = ChartDashStyle.Dash;
            cero.Points.AddXY(rmin * 100.0, 0);
            cero.Points.AddXY(rmax * 100.0, 0);
            chartVAN.Series.Add(cero);

            // Punto de la TIR
            if (tir.HasValue)
            {
                Series puntoTir = CrearPunto("TIR", ColRojo, MarkerStyle.Circle, 13);
                puntoTir.Font = FuenteEtiquetaGrafico;
                int idx = puntoTir.Points.AddXY(tir.Value * 100.0, 0);
                puntoTir.Points[idx].Label = "TIR = " + (tir.Value * 100.0).ToString("0.00", Inv) + " %";
                puntoTir.Points[idx].LabelForeColor = ColRojo;
                chartVAN.Series.Add(puntoTir);
            }

            // Punto del costo de oportunidad
            Series puntoCosto = CrearPunto("Costo de oportunidad", ColNaranja, MarkerStyle.Diamond, 12);
            double vanCosto = SolverNewtonRaphson.VAN(flujos, costoOp);
            if (Math.Abs(vanCosto) <= limite)
            {
                puntoCosto.Points.AddXY(costoOp * 100.0, vanCosto);
            }
            chartVAN.Series.Add(puntoCosto);

            FijarEje(chartVAN.ChartAreas[0].AxisX, rmin * 100.0, rmax * 100.0);
            chartVAN.ChartAreas[0].RecalculateAxesScale();
        }
    }
}
