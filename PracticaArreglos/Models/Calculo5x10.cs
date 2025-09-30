using System;

namespace PracticaArreglos.Models
{
    public class Calculo5x10
    {
        private Random random;

        public Calculo5x10()
        {
            random = new Random();
        }

        /// <summary>
        /// Llena una matriz de 5x10 con números aleatorios
        /// </summary>
        /// <param name="minimo">Valor mínimo para los números aleatorios</param>
        /// <param name="maximo">Valor máximo para los números aleatorios</param>
        /// <returns>Matriz de 5x10 con números aleatorios</returns>
        public int[,] LlenarMatrizAleatoria(int minimo = 1, int maximo = 100)
        {
            int[,] matriz = new int[5, 10];

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    matriz[i, j] = random.Next(minimo, maximo + 1);
                }
            }

            return matriz;
        }

        /// <summary>
        /// Calcula la suma de cada fila
        /// </summary>
        /// <param name="matriz">Matriz de 5x10</param>
        /// <returns>Arreglo A con las sumas de filas</returns>
        public int[] CalcularSumasFilas(int[,] matriz)
        {
            int[] sumasFilas = new int[5];

            for (int i = 0; i < 5; i++)
            {
                int suma = 0;
                for (int j = 0; j < 10; j++)
                {
                    suma += matriz[i, j];
                }
                sumasFilas[i] = suma;
            }

            return sumasFilas;
        }

        /// <summary>
        /// Calcula el promedio de cada fila
        /// </summary>
        /// <param name="matriz">Matriz de 5x10</param>
        /// <returns>Arreglo B con los promedios de filas</returns>
        public double[] CalcularPromediosFilas(int[,] matriz)
        {
            double[] promediosFilas = new double[5];

            for (int i = 0; i < 5; i++)
            {
                int suma = 0;
                for (int j = 0; j < 10; j++)
                {
                    suma += matriz[i, j];
                }
                promediosFilas[i] = (double)suma / 10;
            }

            return promediosFilas;
        }

        /// <summary>
        /// Calcula la suma de cada columna
        /// </summary>
        /// <param name="matriz">Matriz de 5x10</param>
        /// <returns>Arreglo C con las sumas de columnas</returns>
        public int[] CalcularSumasColumnas(int[,] matriz)
        {
            int[] sumasColumnas = new int[10];

            for (int j = 0; j < 10; j++)
            {
                int suma = 0;
                for (int i = 0; i < 5; i++)
                {
                    suma += matriz[i, j];
                }
                sumasColumnas[j] = suma;
            }

            return sumasColumnas;
        }

        /// <summary>
        /// Calcula el promedio de cada columna
        /// </summary>
        /// <param name="matriz">Matriz de 5x10</param>
        /// <returns>Arreglo D con los promedios de columnas</returns>
        public double[] CalcularPromediosColumnas(int[,] matriz)
        {
            double[] promediosColumnas = new double[10];

            for (int j = 0; j < 10; j++)
            {
                int suma = 0;
                for (int i = 0; i < 5; i++)
                {
                    suma += matriz[i, j];
                }
                promediosColumnas[j] = (double)suma / 5;
            }

            return promediosColumnas;
        }

        /// <summary>
        /// Convierte una matriz a string para mostrar
        /// </summary>
        /// <param name="matriz">Matriz a convertir</param>
        /// <returns>String formateado</returns>
        public string MatrizAString(int[,] matriz)
        {
            if (matriz == null) return "";

            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);
            string resultado = "";

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    resultado += matriz[i, j].ToString().PadLeft(4);
                    if (j < columnas - 1) resultado += " ";
                }
                if (i < filas - 1) resultado += "\n";
            }

            return resultado;
        }

        /// <summary>
        /// Convierte un arreglo de enteros a string para mostrar
        /// </summary>
        /// <param name="arreglo">Arreglo a convertir</param>
        /// <param name="nombre">Nombre del arreglo</param>
        /// <returns>String formateado</returns>
        public string ArregloAString(int[] arreglo, string nombre)
        {
            if (arreglo == null) return "";

            string resultado = $"{nombre}: ";
            for (int i = 0; i < arreglo.Length; i++)
            {
                resultado += arreglo[i].ToString().PadLeft(4);
                if (i < arreglo.Length - 1) resultado += " ";
            }

            return resultado;
        }

        /// <summary>
        /// Convierte un arreglo de doubles a string para mostrar
        /// </summary>
        /// <param name="arreglo">Arreglo a convertir</param>
        /// <param name="nombre">Nombre del arreglo</param>
        /// <returns>String formateado</returns>
        public string ArregloAString(double[] arreglo, string nombre)
        {
            if (arreglo == null) return "";

            string resultado = $"{nombre}: ";
            for (int i = 0; i < arreglo.Length; i++)
            {
                resultado += arreglo[i].ToString("F1").PadLeft(5);
                if (i < arreglo.Length - 1) resultado += " ";
            }

            return resultado;
        }

        /// <summary>
        /// Valida si un string representa un número entero válido
        /// </summary>
        /// <param name="texto">Texto a validar</param>
        /// <returns>True si es válido</returns>
        public bool EsNumeroValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            return int.TryParse(texto, out int resultado);
        }

        /// <summary>
        /// Obtiene un ejemplo de matriz 5x10
        /// </summary>
        /// <returns>Matriz de ejemplo</returns>
        public int[,] ObtenerEjemplo()
        {
            return new int[,] {
                {15, 23, 45, 67, 89, 12, 34, 56, 78, 90},
                {11, 22, 33, 44, 55, 66, 77, 88, 99, 10},
                {25, 35, 45, 55, 65, 75, 85, 95, 5, 15},
                {8, 16, 24, 32, 40, 48, 56, 64, 72, 80},
                {3, 7, 11, 15, 19, 23, 27, 31, 35, 39}
            };
        }
    }
}