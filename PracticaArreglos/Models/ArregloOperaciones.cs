using System;
using System.Collections.Generic;

namespace PracticaArreglos.Models
{
    public class ArregloOperaciones
    {
        /// <summary>
        /// Cuenta cuántos ceros aparecen en cada renglón del arreglo
        /// </summary>
        /// <param name="arregloNumeros">Arreglo de strings que representan números</param>
        /// <returns>Arreglo con el conteo de ceros por renglón</returns>
        public int[] ContarCerosPorRenglon(string[] arregloNumeros)
        {
            if (arregloNumeros == null || arregloNumeros.Length == 0)
                return new int[0];

            int[] conteosCeros = new int[arregloNumeros.Length];

            for (int i = 0; i < arregloNumeros.Length; i++)
            {
                conteosCeros[i] = ContarCerosEnNumero(arregloNumeros[i]);
            }

            return conteosCeros;
        }

        /// <summary>
        /// Cuenta cuántos ceros hay en un número representado como string
        /// </summary>
        /// <param name="numero">Número como string</param>
        /// <returns>Cantidad de ceros</returns>
        public int ContarCerosEnNumero(string numero)
        {
            if (string.IsNullOrEmpty(numero))
                return 0;

            int conteo = 0;
            foreach (char digito in numero)
            {
                if (digito == '0')
                    conteo++;
            }
            return conteo;
        }

        /// <summary>
        /// Valida si una cadena representa un número válido (solo dígitos)
        /// </summary>
        /// <param name="texto">Texto a validar</param>
        /// <returns>True si es un número válido</returns>
        public bool EsNumeroValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            foreach (char c in texto)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Obtiene el total de ceros en todo el arreglo
        /// </summary>
        /// <param name="conteosPorRenglon">Arreglo con conteos por renglón</param>
        /// <returns>Total de ceros</returns>
        public int ObtenerTotalCeros(int[] conteosPorRenglon)
        {
            if (conteosPorRenglon == null)
                return 0;

            int total = 0;
            foreach (int conteo in conteosPorRenglon)
            {
                total += conteo;
            }
            return total;
        }

        /// <summary>
        /// Crea un arreglo de ejemplo como el mostrado en la imagen
        /// </summary>
        /// <returns>Arreglo de ejemplo</returns>
        public string[] ObtenerEjemplo()
        {
            return new string[] { "02576", "00038", "29634", "15614", "09250" };
        }
    }
}