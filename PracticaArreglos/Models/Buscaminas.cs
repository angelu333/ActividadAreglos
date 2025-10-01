using System;

namespace PracticaArreglos.Models
{
    public class Buscaminas
    {
        private const char MINA = '*';
        private const char VACIO = '0';
        private Random random;

        public Buscaminas()
        {
            random = new Random();
        }

        /// <summary>
        /// Crea un tablero de buscaminas con las dimensiones y número de minas especificados
        /// </summary>
        /// <param name="filas">Número de filas del tablero</param>
        /// <param name="columnas">Número de columnas del tablero</param>
        /// <param name="numeroMinas">Número de minas a colocar</param>
        /// <returns>Tablero con minas y números de minas adyacentes</returns>
        public char[,] CrearTablero(int filas, int columnas, int numeroMinas)
        {
            if (filas <= 0 || columnas <= 0)
                throw new ArgumentException("Las dimensiones del tablero deben ser positivas");

            if (numeroMinas < 0 || numeroMinas > filas * columnas)
                throw new ArgumentException("El número de minas debe estar entre 0 y el total de celdas");

            char[,] tablero = new char[filas, columnas];

            // Inicializar tablero con celdas vacías
            InicializarTablero(tablero);

            // Colocar minas aleatoriamente
            ColocarMinas(tablero, numeroMinas);

            // Calcular números de minas adyacentes
            CalcularNumerosAdyacentes(tablero);

            return tablero;
        }

        /// <summary>
        /// Inicializa el tablero con celdas vacías
        /// </summary>
        private void InicializarTablero(char[,] tablero)
        {
            int filas = tablero.GetLength(0);
            int columnas = tablero.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    tablero[i, j] = VACIO;
                }
            }
        }

        /// <summary>
        /// Coloca las minas aleatoriamente en el tablero
        /// </summary>
        private void ColocarMinas(char[,] tablero, int numeroMinas)
        {
            int filas = tablero.GetLength(0);
            int columnas = tablero.GetLength(1);
            int minasColocadas = 0;

            while (minasColocadas < numeroMinas)
            {
                int fila = random.Next(0, filas);
                int columna = random.Next(0, columnas);

                if (tablero[fila, columna] != MINA)
                {
                    tablero[fila, columna] = MINA;
                    minasColocadas++;
                }
            }
        }

        /// <summary>
        /// Calcula el número de minas adyacentes para cada celda que no contiene mina
        /// </summary>
        private void CalcularNumerosAdyacentes(char[,] tablero)
        {
            int filas = tablero.GetLength(0);
            int columnas = tablero.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (tablero[i, j] != MINA)
                    {
                        int minasAdyacentes = ContarMinasAdyacentes(tablero, i, j);
                        tablero[i, j] = minasAdyacentes.ToString()[0];
                    }
                }
            }
        }

        /// <summary>
        /// Cuenta las minas en las 8 celdas adyacentes a una posición dada
        /// </summary>
        /// <param name="tablero">Tablero de juego</param>
        /// <param name="fila">Fila de la celda</param>
        /// <param name="columna">Columna de la celda</param>
        /// <returns>Número de minas adyacentes</returns>
        private int ContarMinasAdyacentes(char[,] tablero, int fila, int columna)
        {
            int filas = tablero.GetLength(0);
            int columnas = tablero.GetLength(1);
            int minasAdyacentes = 0;

            // Verificar las 8 direcciones: arriba, abajo, izquierda, derecha y las 4 diagonales
            for (int di = -1; di <= 1; di++)
            {
                for (int dj = -1; dj <= 1; dj++)
                {
                    // Saltar la celda actual
                    if (di == 0 && dj == 0)
                        continue;

                    int nuevaFila = fila + di;
                    int nuevaColumna = columna + dj;

                    // Verificar que esté dentro de los límites del tablero
                    if (nuevaFila >= 0 && nuevaFila < filas && 
                        nuevaColumna >= 0 && nuevaColumna < columnas)
                    {
                        if (tablero[nuevaFila, nuevaColumna] == MINA)
                        {
                            minasAdyacentes++;
                        }
                    }
                }
            }

            return minasAdyacentes;
        }

        /// <summary>
        /// Convierte el tablero a una representación de string para mostrar
        /// </summary>
        /// <param name="tablero">Tablero de juego</param>
        /// <returns>String formateado del tablero</returns>
        public string FormatearTablero(char[,] tablero)
        {
            if (tablero == null)
                return "Tablero vacío";

            int filas = tablero.GetLength(0);
            int columnas = tablero.GetLength(1);
            string resultado = "";

            // Agregar encabezados de columnas
            resultado += "   ";
            for (int j = 0; j < columnas; j++)
            {
                resultado += $" {j:D2}";
            }
            resultado += Environment.NewLine;

            // Agregar filas con sus números
            for (int i = 0; i < filas; i++)
            {
                resultado += $"{i:D2}: ";
                for (int j = 0; j < columnas; j++)
                {
                    resultado += $" {tablero[i, j]} ";
                }
                resultado += Environment.NewLine;
            }

            return resultado;
        }

        /// <summary>
        /// Valida si las dimensiones del tablero son válidas
        /// </summary>
        /// <param name="filas">Número de filas</param>
        /// <param name="columnas">Número de columnas</param>
        /// <returns>True si las dimensiones son válidas</returns>
        public bool ValidarDimensiones(int filas, int columnas)
        {
            return filas > 0 && columnas > 0 && filas <= 20 && columnas <= 20;
        }

        /// <summary>
        /// Valida si el número de minas es apropiado para el tamaño del tablero
        /// </summary>
        /// <param name="filas">Número de filas</param>
        /// <param name="columnas">Número de columnas</param>
        /// <param name="numeroMinas">Número de minas</param>
        /// <returns>True si el número de minas es válido</returns>
        public bool ValidarNumeroMinas(int filas, int columnas, int numeroMinas)
        {
            int totalCeldas = filas * columnas;
            return numeroMinas >= 0 && numeroMinas <= totalCeldas;
        }

        /// <summary>
        /// Obtiene estadísticas del tablero
        /// </summary>
        /// <param name="tablero">Tablero de juego</param>
        /// <returns>String con estadísticas del tablero</returns>
        public string ObtenerEstadisticas(char[,] tablero)
        {
            if (tablero == null)
                return "No hay estadísticas disponibles";

            int filas = tablero.GetLength(0);
            int columnas = tablero.GetLength(1);
            int totalCeldas = filas * columnas;
            int minas = 0;
            int celdasVacias = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (tablero[i, j] == MINA)
                        minas++;
                    else if (tablero[i, j] == VACIO)
                        celdasVacias++;
                }
            }

            return $"Dimensiones: {filas}x{columnas}\r\n" +
                   $"Total de celdas: {totalCeldas}\r\n" +
                   $"Minas: {minas}\r\n" +
                   $"Celdas vacías: {celdasVacias}\r\n" +
                   $"Celdas con números: {totalCeldas - minas - celdasVacias}";
        }

        /// <summary>
        /// Crea un tablero de ejemplo con dimensiones y minas predefinidas
        /// </summary>
        /// <returns>Tablero de ejemplo</returns>
        public char[,] CrearTableroEjemplo()
        {
            return CrearTablero(8, 8, 10);
        }
    }
}
