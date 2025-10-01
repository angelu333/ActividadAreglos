using System;
using System.Collections.Generic;

namespace PracticaArreglos.Models
{
    public class AnalisisCalificaciones
    {
        /// <summary>
        /// Calcula el promedio de cada alumno (fila) en la matriz de calificaciones
        /// </summary>
        /// <param name="calificaciones">Matriz de calificaciones donde filas=alumnos, columnas=parciales</param>
        /// <returns>Arreglo con el promedio de cada alumno</returns>
        public decimal[] CalcularPromedioPorAlumno(decimal[,] calificaciones)
        {
            if (calificaciones == null)
                return new decimal[0];

            int filas = calificaciones.GetLength(0);
            int columnas = calificaciones.GetLength(1);
            decimal[] promedios = new decimal[filas];

            for (int i = 0; i < filas; i++)
            {
                decimal suma = 0;
                for (int j = 0; j < columnas; j++)
                {
                    suma += calificaciones[i, j];
                }
                promedios[i] = suma / columnas;
            }

            return promedios;
        }

        /// <summary>
        /// Encuentra el promedio más alto entre todos los alumnos
        /// </summary>
        /// <param name="promedios">Arreglo de promedios por alumno</param>
        /// <returns>El promedio más alto</returns>
        public decimal ObtenerPromedioMasAlto(decimal[] promedios)
        {
            if (promedios == null || promedios.Length == 0)
                return 0;

            decimal maximo = promedios[0];
            foreach (decimal promedio in promedios)
            {
                if (promedio > maximo)
                    maximo = promedio;
            }
            return maximo;
        }

        /// <summary>
        /// Encuentra el promedio más bajo entre todos los alumnos
        /// </summary>
        /// <param name="promedios">Arreglo de promedios por alumno</param>
        /// <returns>El promedio más bajo</returns>
        public decimal ObtenerPromedioMasBajo(decimal[] promedios)
        {
            if (promedios == null || promedios.Length == 0)
                return 0;

            decimal minimo = promedios[0];
            foreach (decimal promedio in promedios)
            {
                if (promedio < minimo)
                    minimo = promedio;
            }
            return minimo;
        }

        /// <summary>
        /// Cuenta cuántas calificaciones individuales son menores a 7.0 (reprobados)
        /// </summary>
        /// <param name="calificaciones">Matriz de calificaciones</param>
        /// <returns>Número de calificaciones reprobadas</returns>
        public int ContarReprobados(decimal[,] calificaciones)
        {
            if (calificaciones == null)
                return 0;

            int filas = calificaciones.GetLength(0);
            int columnas = calificaciones.GetLength(1);
            int reprobados = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (calificaciones[i, j] < 7.0m)
                        reprobados++;
                }
            }

            return reprobados;
        }

        /// <summary>
        /// Calcula la distribución de calificaciones por rangos
        /// </summary>
        /// <param name="promedios">Arreglo de promedios por alumno</param>
        /// <returns>Diccionario con el conteo por rango</returns>
        public Dictionary<string, int> CalcularDistribucionCalificaciones(decimal[] promedios)
        {
            var distribucion = new Dictionary<string, int>
            {
                {"0.0 - 4.9", 0},
                {"5.0 - 5.9", 0},
                {"6.0 - 6.9", 0},
                {"7.0 - 7.9", 0},
                {"8.0 - 8.9", 0},
                {"9.0 - 10.0", 0}
            };

            if (promedios == null)
                return distribucion;

            foreach (decimal promedio in promedios)
            {
                if (promedio >= 0.0m && promedio <= 4.9m)
                    distribucion["0.0 - 4.9"]++;
                else if (promedio >= 5.0m && promedio <= 5.9m)
                    distribucion["5.0 - 5.9"]++;
                else if (promedio >= 6.0m && promedio <= 6.9m)
                    distribucion["6.0 - 6.9"]++;
                else if (promedio >= 7.0m && promedio <= 7.9m)
                    distribucion["7.0 - 7.9"]++;
                else if (promedio >= 8.0m && promedio <= 8.9m)
                    distribucion["8.0 - 8.9"]++;
                else if (promedio >= 9.0m && promedio <= 10.0m)
                    distribucion["9.0 - 10.0"]++;
            }

            return distribucion;
        }

        /// <summary>
        /// Valida si una calificación está en el rango válido (0-10)
        /// </summary>
        /// <param name="calificacion">Calificación a validar</param>
        /// <returns>True si es válida</returns>
        public bool EsCalificacionValida(decimal calificacion)
        {
            return calificacion >= 0.0m && calificacion <= 10.0m;
        }

        /// <summary>
        /// Crea una matriz de ejemplo con calificaciones de prueba
        /// </summary>
        /// <param name="alumnos">Número de alumnos</param>
        /// <param name="parciales">Número de parciales</param>
        /// <returns>Matriz de ejemplo</returns>
        public decimal[,] CrearMatrizEjemplo(int alumnos, int parciales)
        {
            var random = new Random();
            decimal[,] ejemplo = new decimal[alumnos, parciales];
            
            for (int i = 0; i < alumnos; i++)
            {
                for (int j = 0; j < parciales; j++)
                {
                    // Generar calificaciones entre 5.0 y 10.0 para el ejemplo
                    ejemplo[i, j] = Math.Round((decimal)(random.NextDouble() * 5.0 + 5.0), 1);
                }
            }
            
            return ejemplo;
        }

        /// <summary>
        /// Convierte una matriz de calificaciones a string para mostrar
        /// </summary>
        /// <param name="calificaciones">Matriz de calificaciones</param>
        /// <returns>String formateado de la matriz</returns>
        public string FormatearMatriz(decimal[,] calificaciones)
        {
            if (calificaciones == null)
                return "Matriz vacía";

            int filas = calificaciones.GetLength(0);
            int columnas = calificaciones.GetLength(1);
            string resultado = "";

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    resultado += calificaciones[i, j].ToString("F1");
                    if (j < columnas - 1)
                        resultado += "\t";
                }
                if (i < filas - 1)
                    resultado += Environment.NewLine;
            }

            return resultado;
        }
    }
}
