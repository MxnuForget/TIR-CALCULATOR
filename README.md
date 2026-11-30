# CalculadoraTIR

**Calculadora de la Tasa Interna de Retorno (TIR) mediante el método de Newton-Raphson.**

Aplicación de escritorio desarrollada en C# con Windows Forms para calcular la TIR de una inversión, analizar el Valor Actual Neto (VAN) y visualizar el comportamiento de los flujos de efectivo.

## Descripción

CalculadoraTIR es un proyecto académico de Álgebra II que permite evaluar una inversión a partir de sus flujos de efectivo. La aplicación utiliza el método numérico de Newton-Raphson para aproximar la Tasa Interna de Retorno y presenta los resultados junto con información del proceso de cálculo.

Además del resultado numérico, incluye una tabla de iteraciones y una gráfica del VAN para facilitar la interpretación.

## Funcionalidades

- **Cálculo de la TIR:** utiliza el método de Newton-Raphson para encontrar una aproximación de la tasa.
- **Cálculo del VAN:** permite evaluar el Valor Actual Neto de los flujos de efectivo.
- **Evaluación de la inversión:** compara el VAN con el costo de oportunidad ingresado y muestra una interpretación del resultado.
- **Tabla de iteraciones:** presenta el proceso numérico utilizado para aproximar la TIR.
- **Gráfica del VAN:** muestra la curva del VAN y señala la TIR y el costo de oportunidad.
- **Método paso a paso:** permite revisar las etapas del procedimiento mediante los controles de la aplicación.
- **Interfaz gráfica:** incorpora una pantalla de bienvenida y una interfaz de escritorio con elementos visuales y animaciones.
- **Validación de datos:** comprueba los valores ingresados y muestra mensajes cuando los datos no cumplen las condiciones necesarias.

## Método matemático

La aplicación emplea el método de Newton-Raphson para aproximar la raíz de la función VAN.

La expresión del Valor Actual Neto es:

\[
VAN(r)=\sum_{t=0}^{n}\frac{F_t}{(1+r)^t}
\]

Donde:

- \(F_t\): flujo de efectivo en el periodo \(t\).
- \(r\): tasa de descuento.
- \(n\): número total de periodos.

La fórmula de actualización de Newton-Raphson es:

\[
r_{n+1}=r_n-\frac{VAN(r_n)}{VAN'(r_n)}
\]

El proceso continúa hasta alcanzar la tolerancia definida o el límite de iteraciones establecido por el programa.

## Datos de entrada

Para realizar un cálculo, el usuario debe ingresar:

- Los flujos de efectivo de la inversión, incluido el flujo inicial.
- Una estimación inicial de la tasa (r₀).
- El costo de oportunidad para evaluar el resultado.

La aplicación valida, entre otros aspectos, que existan al menos dos flujos de efectivo y que los valores incluyan al menos un flujo positivo y uno negativo.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Interfaz:** Windows Forms
- **Entorno de desarrollo:** Visual Studio
- **Framework:** .NET Framework 4.8
- **Gráficas:** System.Windows.Forms.DataVisualization

## Estructura del proyecto

```text
TIR-CALCULATOR/
├── CalculadoraTIR.sln
├── CalculadoraTIR/
│   ├── CalculadoraTIR.csproj
│   ├── App.config
│   ├── Program.cs
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   ├── Form1.Animaciones.cs
│   ├── Form1.Grafico.cs
│   ├── FormBienvenida.cs
│   ├── IteracionTIR.cs
│   ├── Logo.cs
│   └── Properties/
│       └── AssemblyInfo.cs
├── Informe de Calculadora TIR Flores Torrico Emanuel (1).pdf
├── Presentacion para la defensa de CalculadoraTIR.pdf
├── LICENSE
└── README.md
```

## Requisitos

- Windows.
- Visual Studio 2022 o una versión compatible.
- .NET Framework 4.8.

## Instalación y ejecución

1. Descarga o clona este repositorio.
2. Abre el archivo `CalculadoraTIR.sln` con Visual Studio.
3. Espera a que Visual Studio cargue el proyecto y sus dependencias.
4. Selecciona la configuración de compilación que desees.
5. Ejecuta el proyecto desde Visual Studio.

## Documentación del proyecto

En el repositorio también se incluyen los documentos académicos relacionados con el desarrollo y la presentación del proyecto:

- **Informe:** [Informe de Calculadora TIR](Informe%20de%20Calculadora%20TIR%20Flores%20Torrico%20Emanuel%20%281%29.pdf)
- **Presentación:** [Presentación para la defensa](Presentacion%20para%20la%20defensa%20de%20CalculadoraTIR.pdf)

## Autor

**Emanuel Flores Torrico**  
Ingeniería de Sistemas – UNIFRANZ  
Cochabamba, Bolivia  
2026

## Licencia

Este proyecto se distribuye bajo la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para conocer sus condiciones.
