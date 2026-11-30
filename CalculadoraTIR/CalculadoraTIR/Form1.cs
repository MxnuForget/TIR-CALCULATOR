using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CalculadoraTIR
{
    // Formulario principal
    public partial class Form1 : Form
    {
        // Colores
        private static readonly Color ColFondo = Color.FromArgb(243, 246, 250);
        private static readonly Color ColAzulOscuro = Color.FromArgb(15, 42, 74);
        private static readonly Color ColAzul = Color.FromArgb(30, 136, 229);
        private static readonly Color ColVerde = Color.FromArgb(46, 125, 50);
        private static readonly Color ColRojo = Color.FromArgb(198, 40, 40);
        private static readonly Color ColNaranja = Color.FromArgb(239, 108, 0);
        private static readonly Color ColTexto = Color.FromArgb(55, 65, 81);
        private static readonly Color ColGris = Color.FromArgb(120, 130, 145);
        private static readonly Color ColBorde = Color.FromArgb(220, 226, 235);
        private static readonly Color ColSuave = Color.FromArgb(232, 238, 246);
        private static readonly Color ColNeutro = Color.FromArgb(236, 239, 244);

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        // Límites
        private const double FlujoMaximo = 1e15;
        private const double PorcentajeMaximo = 1000000;

        // Controles
        private TextBox txtFlujos;
        private TextBox txtEstimacion;
        private TextBox txtCostoOp;
        private Button btnCalcular;
        private Button btnEjemplo;
        private Button btnLimpiar;
        private Button btnMetodo;
        private Button btnPaso;
        private Button btnCurva;
        private Label lblTIR;
        private Label lblVAN;
        private Label lblIteraciones;
        private Label lblDetalle;
        private Label lblVeredicto;
        private Label lblVeredictoDetalle;
        private Label lblExplicacion;
        private Panel pnlVeredicto;
        private DataGridView dgvIteraciones;
        private Chart chartVAN;

        public Form1()
        {
            InitializeComponent();
            ConstruirInterfaz();
            CargarEjemplo();
        }

        // Interfaz
        private void ConstruirInterfaz()
        {
            Text = "Calculadora de TIR – Método de Newton-Raphson";
            Font = new Font("Segoe UI", 10F);
            BackColor = ColFondo;
            ClientSize = new Size(1200, 700);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            // Agrega los paneles
            Controls.Add(CrearPanelDerecho());
            Controls.Add(CrearPanelIzquierdo());
            Controls.Add(CrearEncabezado());

            // La tecla Enter calcula
            AcceptButton = btnCalcular;

            // Limpia el resultado al cambiar un dato
            txtFlujos.TextChanged += DatosModificados;
            txtEstimacion.TextChanged += DatosModificados;
            txtCostoOp.TextChanged += DatosModificados;

            PrepararAnimaciones();
            ReiniciarResultados();
        }

        private Panel CrearEncabezado()
        {
            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 72;
            pnlHeader.BackColor = ColAzulOscuro;

            Panel logo = new Panel();
            logo.SetBounds(18, 10, 48, 48);
            logo.Paint += delegate (object s, PaintEventArgs e)
            {
                Logo.Dibujar(e.Graphics, new Rectangle(0, 0, 47, 47), 1f);
            };

            Label lblAutor = new Label();
            lblAutor.Text = "Emanuel Flores Torrico\nÁlgebra II · Unifranz Cochabamba";
            lblAutor.Dock = DockStyle.Right;
            lblAutor.Width = 300;
            lblAutor.TextAlign = ContentAlignment.MiddleRight;
            lblAutor.Padding = new Padding(0, 0, 25, 0);
            lblAutor.Font = new Font("Segoe UI", 9F);
            lblAutor.ForeColor = Color.FromArgb(190, 210, 235);

            Panel acento = new Panel();
            acento.Dock = DockStyle.Bottom;
            acento.Height = 4;
            acento.BackColor = ColAzul;

            pnlHeader.Controls.Add(lblAutor);
            pnlHeader.Controls.Add(acento);
            pnlHeader.Controls.Add(logo);
            pnlHeader.Controls.Add(CrearEtiqueta("Calculadora de TIR", 76, 6, 18F, FontStyle.Bold, Color.White));
            pnlHeader.Controls.Add(CrearEtiqueta("Tasa Interna de Retorno mediante el método de Newton-Raphson",
                78, 41, 9.5F, FontStyle.Regular, Color.FromArgb(170, 200, 235)));
            return pnlHeader;
        }

        // Panel izquierdo
        private Panel CrearPanelIzquierdo()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Left;
            panel.Width = 400;
            panel.AutoScroll = true;
            panel.AutoScrollMargin = new Size(0, 10);

            // Datos
            Panel entrada = CrearTarjeta(15, 10, 365, 278);
            entrada.Controls.Add(CrearEtiqueta("1.  DATOS DEL PROYECTO", 15, 11, 10F, FontStyle.Bold, ColAzulOscuro));
            entrada.Controls.Add(CrearEtiqueta("Flujos de caja: C0, C1, C2, ...", 15, 36, 9.5F, FontStyle.Regular, ColTexto));

            txtFlujos = CrearCaja(15, 58, 335, new Font("Consolas", 11F));
            txtFlujos.Multiline = true;
            txtFlujos.ScrollBars = ScrollBars.Vertical;
            txtFlujos.Height = 50;
            entrada.Controls.Add(txtFlujos);

            entrada.Controls.Add(CrearEtiqueta("Separa con comas. Decimales con punto, sin miles.", 15, 111, 8.5F, FontStyle.Italic, ColGris));

            entrada.Controls.Add(CrearEtiqueta("Estimación inicial r0 (%)", 15, 132, 9.5F, FontStyle.Regular, ColTexto));
            txtEstimacion = CrearCaja(15, 153, 160, new Font("Segoe UI", 11F));
            entrada.Controls.Add(txtEstimacion);

            entrada.Controls.Add(CrearEtiqueta("Costo de oportunidad (%)", 190, 132, 9.5F, FontStyle.Regular, ColTexto));
            txtCostoOp = CrearCaja(190, 153, 160, new Font("Segoe UI", 11F));
            entrada.Controls.Add(txtCostoOp);

            btnCalcular = CrearBoton("CALCULAR TIR", 15, 190, 335, 40, ColAzul, Color.White, true);
            btnCalcular.Click += btnCalcular_Click;
            entrada.Controls.Add(btnCalcular);

            btnEjemplo = CrearBoton("Cargar ejemplo", 15, 237, 160, 30, ColSuave, ColAzulOscuro, false);
            btnEjemplo.Click += btnEjemplo_Click;
            entrada.Controls.Add(btnEjemplo);

            btnLimpiar = CrearBoton("Limpiar", 190, 237, 160, 30, ColSuave, ColAzulOscuro, false);
            btnLimpiar.Click += btnLimpiar_Click;
            entrada.Controls.Add(btnLimpiar);

            // Resultado
            Panel resultado = CrearTarjeta(15, 298, 365, 308);
            resultado.Controls.Add(CrearEtiqueta("2.  RESULTADO", 15, 11, 10F, FontStyle.Bold, ColAzulOscuro));
            resultado.Controls.Add(CrearEtiqueta("Tasa Interna de Retorno (TIR)", 15, 32, 9F, FontStyle.Regular, ColGris));

            lblTIR = CrearTexto(15, 48, 335, 48, new Font("Segoe UI", 28F, FontStyle.Bold), ColAzul);
            resultado.Controls.Add(lblTIR);

            // VAN e iteraciones
            Panel cajaVAN = CrearIndicador(15, 100, 210, "VAN al costo de oportunidad", out lblVAN);
            Panel cajaIter = CrearIndicador(235, 100, 115, "Iteraciones", out lblIteraciones);
            resultado.Controls.Add(cajaVAN);
            resultado.Controls.Add(cajaIter);

            lblDetalle = CrearTexto(15, 152, 335, 50, new Font("Segoe UI", 9F), ColTexto);
            resultado.Controls.Add(lblDetalle);

            pnlVeredicto = new Panel();
            pnlVeredicto.SetBounds(15, 205, 335, 94);
            lblVeredicto = CrearTexto(12, 8, 311, 30, new Font("Segoe UI", 14F, FontStyle.Bold), Color.White);
            lblVeredictoDetalle = CrearTexto(12, 40, 311, 52, new Font("Segoe UI", 9F), Color.White);
            pnlVeredicto.Controls.Add(lblVeredicto);
            pnlVeredicto.Controls.Add(lblVeredictoDetalle);
            resultado.Controls.Add(pnlVeredicto);

            panel.Controls.Add(entrada);
            panel.Controls.Add(resultado);
            return panel;
        }

        // Panel derecho
        private Panel CrearPanelDerecho()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(0, 10, 15, 10);

            // Botones del método
            Panel barra = new Panel();
            barra.Dock = DockStyle.Top;
            barra.Height = 42;
            barra.BackColor = Color.White;
            barra.Controls.Add(CrearEtiqueta("3.  GRÁFICO Y MÉTODO", 12, 11, 10F, FontStyle.Bold, ColAzulOscuro));

            btnMetodo = CrearBoton("▶  Ver método", 210, 6, 150, 30, ColAzul, Color.White, false);
            btnPaso = CrearBoton("Siguiente paso", 368, 6, 130, 30, ColSuave, ColAzulOscuro, false);
            btnCurva = CrearBoton("Ver curva VAN", 506, 6, 130, 30, ColSuave, ColAzulOscuro, false);
            btnMetodo.Click += btnMetodo_Click;
            btnPaso.Click += btnPaso_Click;
            btnCurva.Click += btnCurva_Click;
            barra.Controls.Add(btnMetodo);
            barra.Controls.Add(btnPaso);
            barra.Controls.Add(btnCurva);

            chartVAN = CrearGrafico();

            lblExplicacion = new Label();
            lblExplicacion.Dock = DockStyle.Top;
            lblExplicacion.Height = 50;
            lblExplicacion.BackColor = Color.FromArgb(255, 248, 225);
            lblExplicacion.ForeColor = ColTexto;
            lblExplicacion.Font = new Font("Segoe UI", 10F);
            lblExplicacion.TextAlign = ContentAlignment.MiddleCenter;

            Label lblTabla = new Label();
            lblTabla.Text = "4.  DETALLE DE LAS ITERACIONES";
            lblTabla.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTabla.ForeColor = ColAzulOscuro;
            lblTabla.Dock = DockStyle.Top;
            lblTabla.Height = 30;
            lblTabla.TextAlign = ContentAlignment.MiddleLeft;

            dgvIteraciones = CrearTabla();

            // El último queda arriba
            panel.Controls.Add(dgvIteraciones);
            panel.Controls.Add(lblTabla);
            panel.Controls.Add(lblExplicacion);
            panel.Controls.Add(chartVAN);
            panel.Controls.Add(barra);

            // Ajusta el alto del gráfico
            panel.Resize += delegate
            {
                chartVAN.Height = Math.Max(250, Math.Min(460, (int)(panel.Height * 0.52)));
            };
            return panel;
        }

        // Crear controles
        private Panel CrearTarjeta(int x, int y, int ancho, int alto)
        {
            Panel p = new Panel();
            p.SetBounds(x, y, ancho, alto);
            p.BackColor = Color.White;
            p.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen lapiz = new Pen(ColBorde))
                using (SolidBrush franja = new SolidBrush(ColAzul))
                {
                    e.Graphics.DrawRectangle(lapiz, 0, 0, p.Width - 1, p.Height - 1);
                    e.Graphics.FillRectangle(franja, 0, 0, p.Width, 3);
                }
            };
            return p;
        }

        private Panel CrearIndicador(int x, int y, int ancho, string titulo, out Label valor)
        {
            Panel p = new Panel();
            p.SetBounds(x, y, ancho, 48);
            p.BackColor = ColFondo;
            p.Controls.Add(CrearEtiqueta(titulo, 6, 3, 8F, FontStyle.Regular, ColGris));
            valor = CrearTexto(6, 20, ancho - 12, 25, new Font("Segoe UI", 12F, FontStyle.Bold), ColAzulOscuro);
            p.Controls.Add(valor);
            return p;
        }

        private Label CrearEtiqueta(string texto, int x, int y, float tamano, FontStyle estilo, Color color)
        {
            Label l = new Label();
            l.Text = texto;
            l.Left = x;
            l.Top = y;
            l.AutoSize = true;
            l.Font = new Font("Segoe UI", tamano, estilo);
            l.ForeColor = color;
            return l;
        }

        // Etiqueta de tamaño fijo
        private Label CrearTexto(int x, int y, int ancho, int alto, Font fuente, Color color)
        {
            Label l = new Label();
            l.SetBounds(x, y, ancho, alto);
            l.Font = fuente;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            return l;
        }

        private TextBox CrearCaja(int x, int y, int ancho, Font fuente)
        {
            TextBox t = new TextBox();
            t.Left = x;
            t.Top = y;
            t.Width = ancho;
            t.Font = fuente;
            t.BorderStyle = BorderStyle.FixedSingle;
            return t;
        }

        private Button CrearBoton(string texto, int x, int y, int ancho, int alto, Color fondo, Color colorTexto, bool negrita)
        {
            Button b = new Button();
            b.Text = texto;
            b.SetBounds(x, y, ancho, alto);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(fondo, 0.25f);
            b.BackColor = fondo;
            b.ForeColor = colorTexto;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", negrita ? 12F : 9.5F, negrita ? FontStyle.Bold : FontStyle.Regular);
            return b;
        }

        private DataGridView CrearTabla()
        {
            DataGridView d = new DataGridView();
            d.Dock = DockStyle.Fill;
            d.BackgroundColor = Color.White;
            d.BorderStyle = BorderStyle.None;
            d.GridColor = ColBorde;
            d.ReadOnly = true;
            d.AllowUserToAddRows = false;
            d.AllowUserToDeleteRows = false;
            d.AllowUserToResizeRows = false;
            d.RowHeadersVisible = false;
            d.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            d.MultiSelect = false;
            d.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            d.EnableHeadersVisualStyles = false;
            d.RowTemplate.Height = 26;

            d.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            d.ColumnHeadersHeight = 30;
            d.ColumnHeadersDefaultCellStyle.BackColor = ColAzulOscuro;
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            d.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            d.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColAzulOscuro;

            d.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            d.DefaultCellStyle.ForeColor = ColTexto;
            d.DefaultCellStyle.Font = new Font("Consolas", 10F);
            d.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 130);
            d.DefaultCellStyle.SelectionForeColor = Color.Black;
            d.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);

            d.Columns.Add("colIter", "Iter.");
            d.Columns.Add("colR", "r");
            d.Columns.Add("colVAN", "VAN(r)");
            d.Columns.Add("colDer", "VAN'(r)");
            d.Columns.Add("colRNuevo", "r nuevo");
            return d;
        }

        // Botones
        private void DatosModificados(object sender, EventArgs e)
        {
            ReiniciarResultados();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double[] flujos;
            string error;

            if (!LeerFlujos(out flujos, out error))
            {
                Advertir(error);
                return;
            }

            double r0;
            double costoOp;

            if (!ConfirmarLectura(flujos))
            {
                return;
            }

            if (!LeerPorcentaje(txtEstimacion.Text, out r0))
            {
                Advertir("La estimación inicial debe ser un número.\nEjemplo: 10");
                return;
            }
            if (!LeerPorcentaje(txtCostoOp.Text, out costoOp))
            {
                Advertir("El costo de oportunidad debe ser un número.\nEjemplo: 12");
                return;
            }

            r0 = r0 / 100.0;
            costoOp = costoOp / 100.0;

            if (r0 <= -0.99 || costoOp <= -0.99 ||
                r0 > PorcentajeMaximo / 100.0 || costoOp > PorcentajeMaximo / 100.0)
            {
                Advertir("Las tasas deben ser mayores a -99 % y no superar 1000000 %.");
                return;
            }

            ResultadoTIR res = SolverNewtonRaphson.CalcularTIRConReintentos(flujos, r0, 0.000001, 50);

            ReiniciarResultados();
            LlenarTabla(res.Iteraciones);

            if (!res.Convergio)
            {
                lblDetalle.Text = res.Mensaje;
                PonerVeredicto(ColNaranja, Color.White, "NO SE PUDO CALCULAR", "Revisa los datos o cambia la estimación inicial.");
                GraficarFuncionVAN(flujos, null, costoOp);
                return;
            }

            MostrarResultado(res, flujos, r0, costoOp);
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            CargarEjemplo();
            ReiniciarResultados();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFlujos.Clear();
            txtEstimacion.Text = "10";
            txtCostoOp.Text = "12";
            ReiniciarResultados();
            txtFlujos.Focus();
        }

        // Resultado
        private void CargarEjemplo()
        {
            txtFlujos.Text = "-10000, 3000, 3000, 4000, 4000, 5000";
            txtEstimacion.Text = "10";
            txtCostoOp.Text = "12";
        }

        private void MostrarResultado(ResultadoTIR res, double[] flujos, double r0, double costoOp)
        {
            double tirPct = res.TIR * 100.0;
            double costoPct = costoOp * 100.0;
            double vanCosto = SolverNewtonRaphson.VAN(flujos, costoOp);
            int cambios = SolverNewtonRaphson.CambiosDeSigno(flujos);

            lblVAN.Text = vanCosto.ToString("N2", Inv);
            lblIteraciones.Text = res.Iteraciones.Count.ToString(Inv);

            string detalle = string.Format(Inv, "{0} flujos (C0 a C{1}). Convergió correctamente.",
                flujos.Length, flujos.Length - 1);

            if (res.R0Usado != r0)
            {
                detalle += string.Format(Inv, "\nTu r0 no convergió; se usó r0 = {0:0.##} %.", res.R0Usado * 100.0);
            }
            if (cambios > 1)
            {
                detalle += "\nAtención: puede haber más de una TIR.";
            }
            lblDetalle.Text = detalle;

            // Se decide con el VAN
            double escala = SumaAbsoluta(flujos);
            bool primeroPositivo = Array.Find(flujos, delegate (double x) { return x != 0; }) > 0;
            string explicacion;

            if (cambios > 1)
            {
                explicacion = string.Format(Inv,
                    "Los flujos cambian de signo {0} veces: la TIR no basta. Se decide con el VAN.",
                    cambios);
            }
            else if (primeroPositivo)
            {
                explicacion = string.Format(Inv,
                    "Financiamiento: conviene si la TIR ({0:0.00} %) es menor que el costo ({1:0.##} %).",
                    tirPct, costoPct);
            }
            else
            {
                explicacion = string.Format(Inv,
                    "TIR: {0:0.00} %. Costo de oportunidad: {1:0.##} %.",
                    tirPct, costoPct);
            }

            Color fondo;
            string titulo;

            if (Math.Abs(vanCosto) <= escala * 1e-6)
            {
                fondo = ColNaranja;
                titulo = "●  ES INDIFERENTE";
                explicacion = "El VAN al costo de oportunidad es cero: no se gana ni se pierde frente a la alternativa.";
            }
            else if (vanCosto > 0)
            {
                fondo = ColVerde;
                titulo = primeroPositivo ? "✔  SÍ CONVIENE" : "✔  SÍ CONVIENE INVERTIR";
            }
            else
            {
                fondo = ColRojo;
                titulo = primeroPositivo ? "✖  NO CONVIENE" : "✖  NO CONVIENE INVERTIR";
            }

            GraficarFuncionVAN(flujos, res.TIR, costoOp);
            GuardarCalculo(res, flujos, costoOp);

            // Muestra el resultado con animación
            AnimarResultado(tirPct, fondo, titulo, explicacion);
        }

        private static double SumaAbsoluta(double[] flujos)
        {
            double suma = 0;
            foreach (double flujo in flujos)
            {
                suma += Math.Abs(flujo);
            }
            return suma;
        }

        private void PonerVeredicto(Color fondo, Color colorTexto, string titulo, string detalle)
        {
            pnlVeredicto.BackColor = fondo;
            lblVeredicto.ForeColor = colorTexto;
            lblVeredictoDetalle.ForeColor = colorTexto;
            lblVeredicto.Text = titulo;
            lblVeredictoDetalle.Text = detalle;
        }

        private void ReiniciarResultados()
        {
            DetenerAnimaciones();
            lblTIR.Text = "—";
            lblTIR.ForeColor = ColGris;
            lblVAN.Text = "—";
            lblIteraciones.Text = "—";
            lblDetalle.Text = "Ingresa los flujos y presiona CALCULAR TIR.";
            PonerVeredicto(ColNeutro, ColGris, "Sin calcular", "Aquí aparecerá si conviene o no invertir.");
            dgvIteraciones.Rows.Clear();
            LimpiarGrafico();
        }

        private void LlenarTabla(List<IteracionTIR> iteraciones)
        {
            dgvIteraciones.Rows.Clear();

            foreach (IteracionTIR it in iteraciones)
            {
                dgvIteraciones.Rows.Add(
                    it.Numero,
                    it.R.ToString("0.000000", Inv),
                    it.ValorVAN.ToString("0.0000", Inv),
                    it.DerivadaVAN.ToString("0.0000", Inv),
                    it.RNuevo.ToString("0.000000", Inv));
            }

            if (dgvIteraciones.Rows.Count > 0)
            {
                DataGridViewRow ultima = dgvIteraciones.Rows[dgvIteraciones.Rows.Count - 1];
                ultima.DefaultCellStyle.BackColor = Color.FromArgb(220, 240, 222);
                ultima.DefaultCellStyle.Font = new Font("Consolas", 10F, FontStyle.Bold);
            }
            dgvIteraciones.ClearSelection();
        }

        // Validación
        private bool LeerFlujos(out double[] flujos, out string error)
        {
            flujos = null;
            error = "";

            string[] partes = txtFlujos.Text.Split(
                new char[] { ',', ';', '\n', '\r', '\t', ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            List<double> lista = new List<double>();

            foreach (string p in partes)
            {
                double valor;
                if (!double.TryParse(p, NumberStyles.Float, Inv, out valor))
                {
                    error = "El valor \"" + p + "\" no es un número válido.\n\nUsa números separados por coma.\nEjemplo: -10000, 3000, 4000";
                    return false;
                }
                if (double.IsNaN(valor) || Math.Abs(valor) > FlujoMaximo)
                {
                    error = "El valor \"" + p + "\" está fuera del rango permitido.";
                    return false;
                }
                lista.Add(valor);
            }

            if (lista.Count < 2)
            {
                error = "Ingresa al menos 2 flujos de caja (la inversión inicial y un ingreso).";
                return false;
            }

            bool hayNegativo = lista.Exists(delegate (double x) { return x < 0; });
            bool hayPositivo = lista.Exists(delegate (double x) { return x > 0; });

            if (!hayNegativo || !hayPositivo)
            {
                error = "Los flujos deben incluir al menos un valor negativo (inversión) y uno positivo (ingreso).\nSi todos tienen el mismo signo, la TIR no existe.";
                return false;
            }

            flujos = lista.ToArray();
            return true;
        }

        // Confirma si el formato es dudoso
        private bool ConfirmarLectura(double[] flujos)
        {
            string texto = txtFlujos.Text;
            bool comaDudosa = Regex.IsMatch(texto, @"\d,(\d{1,2}|000)(?![\d.])");
            bool puntoDeMiles = Regex.IsMatch(texto, @"(?<![\d.])[1-9]\d{0,2}(\.000)+(?![\d.])");

            if (!comaDudosa && !puntoDeMiles)
            {
                return true;
            }

            string lectura = "";
            for (int i = 0; i < flujos.Length && i < 12; i++)
            {
                lectura += "C" + i + " = " + flujos[i].ToString(Inv) + "\n";
            }
            if (flujos.Length > 12)
            {
                lectura += "...\n";
            }

            DialogResult respuesta = MessageBox.Show(this,
                "La coma separa flujos y el punto marca decimales (no se usan separadores de miles).\n\n" +
                "Se leyeron " + flujos.Length + " flujos:\n" + lectura + "\n¿Es correcto?",
                "Revisa los flujos", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            return respuesta == DialogResult.Yes;
        }

        private bool LeerPorcentaje(string texto, out double valor)
        {
            string limpio = texto.Trim().Replace("%", "").Replace(',', '.');
            return double.TryParse(limpio, NumberStyles.Float, Inv, out valor)
                && !double.IsNaN(valor) && !double.IsInfinity(valor);
        }

        private void Advertir(string mensaje)
        {
            MessageBox.Show(this, mensaje, "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
