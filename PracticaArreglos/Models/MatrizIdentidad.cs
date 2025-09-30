using System;

namespace PracticaArreglos.Models
{
    public class MatrizIdentidad
    {
        /// <summary>
        /// Genera una matriz identidad de tamaño NxN
        /// </summary>
        /// <param name="tamaño">Tamaño de la matriz cuadrada</param>
        /// <returns>Matriz identidad</returns>
        public int[,] GenerarMatrizIdentidad(int tamaño)
        {
            if (tamaño <= 0)
                throw new ArgumentException("El tamaño debe ser un número positivo mayor a 0");

            int[,] matriz = new int[tamaño, tamaño];

            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    // Diagonal principal = 1, resto = 0
                    matriz[i, j] = (i == j) ? 1 : 0;
                }
            }

            return matriz;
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

            return int.TryParse(texto, out int resultado) && resultado > 0;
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
                    resultado += matriz[i, j].ToString().PadLeft(3);
                    if (j < columnas - 1) resultado += " ";
                }
                if (i < filas - 1) resultado += "\n";
            }

            return resultado;
        }

        /// <summary>
        /// Obtiene un ejemplo de matriz identidad 3x3
        /// </summary>
        /// <returns>Matriz identidad 3x3</returns>
        public int[,] ObtenerEjemplo()
        {
            return new int[,] { {1, 0, 0}, {0, 1, 0}, {0, 0, 1} };
        }
    }
}