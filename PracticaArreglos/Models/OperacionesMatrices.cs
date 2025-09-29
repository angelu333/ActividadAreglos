using System;

namespace PracticaArreglos.Models
{
    public class OperacionesMatrices
    {
        /// <summary>
        /// Suma dos matrices
        /// </summary>
        public decimal[,] SumarMatrices(decimal[,] matriz1, decimal[,] matriz2)
        {
            ValidarMatricesParaOperacion(matriz1, matriz2);
            
            int filas = matriz1.GetLength(0);
            int columnas = matriz1.GetLength(1);
            decimal[,] resultado = new decimal[filas, columnas];
            
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    resultado[i, j] = matriz1[i, j] + matriz2[i, j];
                }
            }
            
            return resultado;
        }

        /// <summary>
        /// Resta dos matrices
        /// </summary>
        public decimal[,] RestarMatrices(decimal[,] matriz1, decimal[,] matriz2)
        {
            ValidarMatricesParaOperacion(matriz1, matriz2);
            
            int filas = matriz1.GetLength(0);
            int columnas = matriz1.GetLength(1);
            decimal[,] resultado = new decimal[filas, columnas];
            
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    resultado[i, j] = matriz1[i, j] - matriz2[i, j];
                }
            }
            
            return resultado;
        }

        /// <summary>
        /// Multiplica dos matrices
        /// </summary>
        public decimal[,] MultiplicarMatrices(decimal[,] matriz1, decimal[,] matriz2)
        {
            if (matriz1 == null || matriz2 == null)
                throw new ArgumentException("Las matrices no pueden ser nulas");

            int filas1 = matriz1.GetLength(0);
            int columnas1 = matriz1.GetLength(1);
            int filas2 = matriz2.GetLength(0);
            int columnas2 = matriz2.GetLength(1);

            if (columnas1 != filas2)
                throw new ArgumentException("El número de columnas de la primera matriz debe ser igual al número de filas de la segunda matriz");

            decimal[,] resultado = new decimal[filas1, columnas2];

            for (int i = 0; i < filas1; i++)
            {
                for (int j = 0; j < columnas2; j++)
                {
                    decimal suma = 0;
                    for (int k = 0; k < columnas1; k++)
                    {
                        suma += matriz1[i, k] * matriz2[k, j];
                    }
                    resultado[i, j] = suma;
                }
            }

            return resultado;
        }

        /// <summary>
        /// Divide dos matrices (elemento por elemento)
        /// </summary>
        public decimal[,] DividirMatrices(decimal[,] matriz1, decimal[,] matriz2)
        {
            ValidarMatricesParaOperacion(matriz1, matriz2);
            
            int filas = matriz1.GetLength(0);
            int columnas = matriz1.GetLength(1);
            decimal[,] resultado = new decimal[filas, columnas];
            
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (matriz2[i, j] == 0)
                        throw new DivideByZeroException($"División por cero en la posición [{i},{j}]");
                    
                    resultado[i, j] = matriz1[i, j] / matriz2[i, j];
                }
            }
            
            return resultado;
        }

        /// <summary>
        /// Valida que las matrices tengan las mismas dimensiones
        /// </summary>
        private void ValidarMatricesParaOperacion(decimal[,] matriz1, decimal[,] matriz2)
        {
            if (matriz1 == null || matriz2 == null)
                throw new ArgumentException("Las matrices no pueden ser nulas");

            if (matriz1.GetLength(0) != matriz2.GetLength(0) || 
                matriz1.GetLength(1) != matriz2.GetLength(1))
                throw new ArgumentException("Las matrices deben tener las mismas dimensiones");
        }

        /// <summary>
        /// Convierte una matriz a string para mostrar
        /// </summary>
        public string MatrizAString(decimal[,] matriz)
        {
            if (matriz == null) return "";

            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);
            string resultado = "";

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    resultado += matriz[i, j].ToString("F2").PadLeft(8);
                    if (j < columnas - 1) resultado += " ";
                }
                if (i < filas - 1) resultado += "\n";
            }

            return resultado;
        }

        /// <summary>
        /// Crea una matriz desde un string con formato "1,2;3,4"
        /// </summary>
        public decimal[,] StringAMatriz(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("El texto no puede estar vacío");

            string[] filas = texto.Split(';');
            string[] primeraFila = filas[0].Split(',');
            
            decimal[,] matriz = new decimal[filas.Length, primeraFila.Length];

            for (int i = 0; i < filas.Length; i++)
            {
                string[] elementos = filas[i].Split(',');
                
                if (elementos.Length != primeraFila.Length)
                    throw new ArgumentException("Todas las filas deben tener el mismo número de elementos");

                for (int j = 0; j < elementos.Length; j++)
                {
                    if (!decimal.TryParse(elementos[j].Trim(), out matriz[i, j]))
                        throw new ArgumentException($"El valor '{elementos[j]}' no es un número válido");
                }
            }

            return matriz;
        }
    }
}