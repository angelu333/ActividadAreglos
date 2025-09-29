using System;

namespace PracticaArreglos.Models
{
    public class CuadradoMagico
    {
        /// <summary>
        /// Verifica si una matriz es un cuadrado mágico
        /// </summary>
        /// <param name="matriz">Matriz a verificar</param>
        /// <returns>True si es cuadrado mágico</returns>
        public bool EsCuadradoMagico(decimal[,] matriz)
        {
            if (matriz == null)
                return false;

            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);

            // Debe ser una matriz cuadrada
            if (filas != columnas)
                return false;

            int n = filas;
            decimal sumaEsperada = CalcularSumaFila(matriz, 0);

            // Verificar sumas de filas
            for (int i = 0; i < n; i++)
            {
                if (CalcularSumaFila(matriz, i) != sumaEsperada)
                    return false;
            }

            // Verificar sumas de columnas
            for (int j = 0; j < n; j++)
            {
                if (CalcularSumaColumna(matriz, j) != sumaEsperada)
                    return false;
            }

            // Verificar diagonal principal
            if (CalcularSumaDiagonalPrincipal(matriz) != sumaEsperada)
                return false;

            // Verificar diagonal secundaria
            if (CalcularSumaDiagonalSecundaria(matriz) != sumaEsperada)
                return false;

            return true;
        }

        /// <summary>
        /// Calcula la suma de una fila específica
        /// </summary>
        public decimal CalcularSumaFila(decimal[,] matriz, int fila)
        {
            decimal suma = 0;
            int columnas = matriz.GetLength(1);
            
            for (int j = 0; j < columnas; j++)
            {
                suma += matriz[fila, j];
            }
            
            return suma;
        }

        /// <summary>
        /// Calcula la suma de una columna específica
        /// </summary>
        public decimal CalcularSumaColumna(decimal[,] matriz, int columna)
        {
            decimal suma = 0;
            int filas = matriz.GetLength(0);
            
            for (int i = 0; i < filas; i++)
            {
                suma += matriz[i, columna];
            }
            
            return suma;
        }

        /// <summary>
        /// Calcula la suma de la diagonal principal
        /// </summary>
        public decimal CalcularSumaDiagonalPrincipal(decimal[,] matriz)
        {
            decimal suma = 0;
            int n = matriz.GetLength(0);
            
            for (int i = 0; i < n; i++)
            {
                suma += matriz[i, i];
            }
            
            return suma;
        }

        /// <summary>
        /// Calcula la suma de la diagonal secundaria
        /// </summary>
        public decimal CalcularSumaDiagonalSecundaria(decimal[,] matriz)
        {
            decimal suma = 0;
            int n = matriz.GetLength(0);
            
            for (int i = 0; i < n; i++)
            {
                suma += matriz[i, n - 1 - i];
            }
            
            return suma;
        }

        /// <summary>
        /// Obtiene la constante mágica esperada para un cuadrado mágico de orden n
        /// </summary>
        public decimal ObtenerConstanteMagica(int n)
        {
            return n * (n * n + 1) / 2;
        }
    }
}