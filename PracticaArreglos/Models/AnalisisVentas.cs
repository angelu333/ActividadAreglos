using System;

namespace PracticaArreglos.Models
{
    public class AnalisisVentas
    {
        /// <summary>
        /// Obtiene la matriz de ventas de 12x7 (meses x días de la semana)
        /// </summary>
        /// <returns>Matriz con datos de ventas</returns>
        public int[,] ObtenerMatrizVentas()
        {
            // Matriz de ventas: 12 meses x 7 días de la semana
            // Lunes=0, Martes=1, Miércoles=2, Jueves=3, Viernes=4, Sábado=5, Domingo=6
            return new int[,] {
                // Enero
                {120, 135, 150, 145, 160, 180, 200},
                // Febrero
                {110, 125, 140, 135, 150, 170, 190},
                // Marzo
                {130, 145, 160, 155, 170, 190, 210},
                // Abril
                {125, 140, 155, 150, 165, 185, 205},
                // Mayo
                {140, 155, 170, 165, 180, 200, 220},
                // Junio
                {135, 150, 165, 160, 175, 195, 215},
                // Julio
                {145, 160, 175, 170, 185, 205, 225},
                // Agosto
                {150, 165, 180, 175, 190, 210, 230},
                // Septiembre
                {140, 155, 170, 165, 180, 200, 220},
                // Octubre
                {155, 170, 185, 180, 195, 215, 235},
                // Noviembre
                {160, 175, 190, 185, 200, 220, 240},
                // Diciembre
                {170, 185, 200, 195, 210, 230, 250}
            };
        }

        /// <summary>
        /// Encuentra la menor venta en la matriz
        /// </summary>
        /// <param name="matriz">Matriz de ventas</param>
        /// <returns>Tupla con (valor, mes, día)</returns>
        public (int valor, int mes, int dia) EncontrarMenorVenta(int[,] matriz)
        {
            int menorValor = int.MaxValue;
            int mesMenor = 0;
            int diaMenor = 0;

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (matriz[i, j] < menorValor)
                    {
                        menorValor = matriz[i, j];
                        mesMenor = i;
                        diaMenor = j;
                    }
                }
            }

            return (menorValor, mesMenor, diaMenor);
        }

        /// <summary>
        /// Encuentra la mayor venta en la matriz
        /// </summary>
        /// <param name="matriz">Matriz de ventas</param>
        /// <returns>Tupla con (valor, mes, día)</returns>
        public (int valor, int mes, int dia) EncontrarMayorVenta(int[,] matriz)
        {
            int mayorValor = int.MinValue;
            int mesMayor = 0;
            int diaMayor = 0;

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (matriz[i, j] > mayorValor)
                    {
                        mayorValor = matriz[i, j];
                        mesMayor = i;
                        diaMayor = j;
                    }
                }
            }

            return (mayorValor, mesMayor, diaMayor);
        }

        /// <summary>
        /// Calcula la venta total de todo el año
        /// </summary>
        /// <param name="matriz">Matriz de ventas</param>
        /// <returns>Total de ventas</returns>
        public int CalcularVentaTotal(int[,] matriz)
        {
            int total = 0;

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    total += matriz[i, j];
                }
            }

            return total;
        }

        /// <summary>
        /// Calcula la venta por cada día de la semana (suma de todos los meses)
        /// </summary>
        /// <param name="matriz">Matriz de ventas</param>
        /// <returns>Arreglo con ventas por día de la semana</returns>
        public int[] CalcularVentasPorDia(int[,] matriz)
        {
            int[] ventasPorDia = new int[7];

            for (int j = 0; j < 7; j++)
            {
                int suma = 0;
                for (int i = 0; i < 12; i++)
                {
                    suma += matriz[i, j];
                }
                ventasPorDia[j] = suma;
            }

            return ventasPorDia;
        }

        /// <summary>
        /// Obtiene el nombre del mes
        /// </summary>
        /// <param name="mes">Índice del mes (0-11)</param>
        /// <returns>Nombre del mes</returns>
        public string ObtenerNombreMes(int mes)
        {
            string[] meses = {
                "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
            };

            return meses[mes];
        }

        /// <summary>
        /// Obtiene el nombre del día de la semana
        /// </summary>
        /// <param name="dia">Índice del día (0-6)</param>
        /// <returns>Nombre del día</returns>
        public string ObtenerNombreDia(int dia)
        {
            string[] dias = {
                "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo"
            };

            return dias[dia];
        }

        /// <summary>
        /// Convierte una matriz a string para mostrar
        /// </summary>
        /// <param name="matriz">Matriz a convertir</param>
        /// <returns>String formateado</returns>
        public string MatrizAString(int[,] matriz)
        {
            if (matriz == null) return "";

            string resultado = "Matriz de Ventas (12 meses x 7 días):\n";
            resultado += "        L   M   X   J   V   S   D\n";

            string[] meses = {
                "Ene", "Feb", "Mar", "Abr", "May", "Jun",
                "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"
            };

            for (int i = 0; i < 12; i++)
            {
                resultado += $"{meses[i],3}: ";
                for (int j = 0; j < 7; j++)
                {
                    resultado += matriz[i, j].ToString().PadLeft(3) + " ";
                }
                resultado += "\n";
            }

            return resultado;
        }

        /// <summary>
        /// Convierte un arreglo de ventas por día a string
        /// </summary>
        /// <param name="ventasPorDia">Arreglo de ventas por día</param>
        /// <returns>String formateado</returns>
        public string VentasPorDiaAString(int[] ventasPorDia)
        {
            if (ventasPorDia == null) return "";

            string resultado = "Ventas por día de la semana:\n";
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

            for (int i = 0; i < 7; i++)
            {
                resultado += $"{dias[i],10}: {ventasPorDia[i],4}\n";
            }

            return resultado;
        }
    }
}