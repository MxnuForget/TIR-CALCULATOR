using System;
using System.Collections.Generic;

namespace CalculadoraTIR
{
    // Una fila de la tabla de iteraciones
    public class IteracionTIR
    {
        public int Numero { get; set; }
        public double R { get; set; }
        public double ValorVAN { get; set; }
        public double DerivadaVAN { get; set; }
        public double RNuevo { get; set; }
    }

    // Resultado completo del método
    public class ResultadoTIR
    {
        public bool Convergio { get; set; }
        public double TIR { get; set; }
        public string Mensaje { get; set; }
        public double R0Usado { get; set; }
        public List<IteracionTIR> Iteraciones { get; set; }
    }

    // Método de Newton-Raphson
    public class SolverNewtonRaphson
    {
        // VAN(r) = C0 + C1/(1+r)^1 + ... + Cn/(1+r)^n
        public static double VAN(double[] flujos, double r)
        {
            double suma = 0;
            for (int t = 0; t < flujos.Length; t++)
            {
                suma += flujos[t] / Math.Pow(1 + r, t);
            }
            return suma;
        }

        // VAN'(r) = -Σ t * Ct / (1+r)^(t+1)
        public static double DerivadaVAN(double[] flujos, double r)
        {
            double suma = 0;
            for (int t = 1; t < flujos.Length; t++)
            {
                suma += t * flujos[t] / Math.Pow(1 + r, t + 1);
            }
            return -suma;
        }

        // Cuenta los cambios de signo
        public static int CambiosDeSigno(double[] flujos)
        {
            int cambios = 0;
            int anterior = 0;
            foreach (double flujo in flujos)
            {
                int signo = Math.Sign(flujo);
                if (signo == 0) continue;
                if (anterior != 0 && signo != anterior) cambios++;
                anterior = signo;
            }
            return cambios;
        }

        // Si r0 falla, prueba con otros valores
        public static ResultadoTIR CalcularTIRConReintentos(double[] flujos, double r0, double tolerancia, int maxIteraciones)
        {
            ResultadoTIR original = CalcularTIR(flujos, r0, tolerancia, maxIteraciones);
            if (original.Convergio) return original;

            double[] alternativas = { 0.1, 0.0, -0.5, -0.9, 0.5, 1.0, 5.0 };
            foreach (double alternativa in alternativas)
            {
                ResultadoTIR intento = CalcularTIR(flujos, alternativa, tolerancia, maxIteraciones);
                if (intento.Convergio) return intento;
            }
            return original;
        }

        // r(k+1) = r(k) - VAN(r(k)) / VAN'(r(k))
        public static ResultadoTIR CalcularTIR(double[] flujos, double r0, double tolerancia, int maxIteraciones)
        {
            ResultadoTIR resultado = new ResultadoTIR();
            resultado.Iteraciones = new List<IteracionTIR>();
            resultado.Convergio = false;
            resultado.R0Usado = r0;

            double r = r0;

            for (int k = 1; k <= maxIteraciones; k++)
            {
                if (r <= -0.999999)
                {
                    resultado.Mensaje = "El método salió del dominio válido (r ≤ -100 %). Prueba con otra estimación inicial.";
                    return resultado;
                }

                double van = VAN(flujos, r);
                double derivada = DerivadaVAN(flujos, r);

                if (Math.Abs(derivada) < 1e-12)
                {
                    resultado.Mensaje = "La derivada del VAN es casi cero (división entre cero). Prueba con otra estimación inicial.";
                    return resultado;
                }

                double rNuevo = r - van / derivada;

                if (double.IsNaN(rNuevo) || double.IsInfinity(rNuevo))
                {
                    resultado.Mensaje = "El método produjo un valor no válido. Prueba con otra estimación inicial.";
                    return resultado;
                }

                resultado.Iteraciones.Add(new IteracionTIR
                {
                    Numero = k,
                    R = r,
                    ValorVAN = van,
                    DerivadaVAN = derivada,
                    RNuevo = rNuevo
                });

                if (Math.Abs(rNuevo - r) < tolerancia)
                {
                    resultado.Convergio = true;
                    resultado.TIR = rNuevo;
                    resultado.Mensaje = "Convergió correctamente.";
                    return resultado;
                }

                r = rNuevo;
            }

            resultado.Mensaje = "No convergió en " + maxIteraciones + " iteraciones. Prueba con otra estimación inicial.";
            return resultado;
        }
    }
}
