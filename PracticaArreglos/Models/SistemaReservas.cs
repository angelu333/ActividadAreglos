using System;

namespace PracticaArreglos.Models
{
    public class SistemaReservas
    {
        private const char LIBRE = 'L';
        private const char OCUPADO = 'O';
        private char[,] asientos;
        private int filas;
        private int columnas;

        public SistemaReservas()
        {
            // Constructor por defecto
        }

        /// <summary>
        /// Inicializa el sistema de reservas con las dimensiones especificadas
        /// </summary>
        /// <param name="filas">Número de filas de asientos</param>
        /// <param name="columnas">Número de columnas de asientos</param>
        public void InicializarSala(int filas, int columnas)
        {
            if (filas <= 0 || columnas <= 0)
                throw new ArgumentException("Las dimensiones deben ser positivas");

            if (filas > 20 || columnas > 30)
                throw new ArgumentException("Las dimensiones no pueden exceder 20x30");

            this.filas = filas;
            this.columnas = columnas;
            this.asientos = new char[filas, columnas];

            // Inicializar todos los asientos como libres
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    asientos[i, j] = LIBRE;
                }
            }
        }

        /// <summary>
        /// Intenta reservar un asiento específico
        /// </summary>
        /// <param name="fila">Fila del asiento (0-indexado)</param>
        /// <param name="columna">Columna del asiento (0-indexado)</param>
        /// <returns>True si la reserva fue exitosa, False si ya está ocupado</returns>
        public bool ReservarAsiento(int fila, int columna)
        {
            if (!EsPosicionValida(fila, columna))
                throw new ArgumentException("Posición de asiento inválida");

            if (asientos[fila, columna] == LIBRE)
            {
                asientos[fila, columna] = OCUPADO;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Libera un asiento previamente reservado
        /// </summary>
        /// <param name="fila">Fila del asiento</param>
        /// <param name="columna">Columna del asiento</param>
        /// <returns>True si la liberación fue exitosa</returns>
        public bool LiberarAsiento(int fila, int columna)
        {
            if (!EsPosicionValida(fila, columna))
                throw new ArgumentException("Posición de asiento inválida");

            if (asientos[fila, columna] == OCUPADO)
            {
                asientos[fila, columna] = LIBRE;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Verifica si un asiento está libre
        /// </summary>
        /// <param name="fila">Fila del asiento</param>
        /// <param name="columna">Columna del asiento</param>
        /// <returns>True si está libre</returns>
        public bool EstaAsientoLibre(int fila, int columna)
        {
            if (!EsPosicionValida(fila, columna))
                return false;

            return asientos[fila, columna] == LIBRE;
        }

        /// <summary>
        /// Verifica si una posición es válida dentro del rango de la sala
        /// </summary>
        /// <param name="fila">Fila a verificar</param>
        /// <param name="columna">Columna a verificar</param>
        /// <returns>True si la posición es válida</returns>
        private bool EsPosicionValida(int fila, int columna)
        {
            return fila >= 0 && fila < filas && columna >= 0 && columna < columnas;
        }

        /// <summary>
        /// Obtiene el estado actual de todos los asientos
        /// </summary>
        /// <returns>Matriz de caracteres representando el estado de los asientos</returns>
        public char[,] ObtenerEstadoAsientos()
        {
            if (asientos == null)
                return new char[0, 0];

            char[,] copia = new char[filas, columnas];
            Array.Copy(asientos, copia, asientos.Length);
            return copia;
        }

        /// <summary>
        /// Convierte el estado de los asientos a una representación de string
        /// </summary>
        /// <returns>String formateado de la sala de asientos</returns>
        public string FormatearSala()
        {
            if (asientos == null)
                return "Sala no inicializada";

            string resultado = "";
            
            // Agregar encabezados de columnas
            resultado += "   ";
            for (int j = 0; j < columnas; j++)
            {
                resultado += $" {j + 1:D2}";
            }
            resultado += Environment.NewLine;

            // Agregar filas con sus números
            for (int i = 0; i < filas; i++)
            {
                resultado += $"{i + 1:D2}: ";
                for (int j = 0; j < columnas; j++)
                {
                    resultado += $" {asientos[i, j]} ";
                }
                resultado += Environment.NewLine;
            }

            return resultado;
        }

        /// <summary>
        /// Obtiene estadísticas de la sala
        /// </summary>
        /// <returns>String con estadísticas de ocupación</returns>
        public string ObtenerEstadisticas()
        {
            if (asientos == null)
                return "Sala no inicializada";

            int totalAsientos = filas * columnas;
            int asientosOcupados = 0;
            int asientosLibres = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (asientos[i, j] == OCUPADO)
                        asientosOcupados++;
                    else
                        asientosLibres++;
                }
            }

            double porcentajeOcupacion = totalAsientos > 0 ? (double)asientosOcupados / totalAsientos * 100 : 0;

            return $"ESTADÍSTICAS DE LA SALA:\r\n" +
                   $"======================\r\n" +
                   $"Dimensiones: {filas}x{columnas}\r\n" +
                   $"Total de asientos: {totalAsientos}\r\n" +
                   $"Asientos ocupados: {asientosOcupados}\r\n" +
                   $"Asientos libres: {asientosLibres}\r\n" +
                   $"Ocupación: {porcentajeOcupacion:F1}%";
        }

        /// <summary>
        /// Busca asientos libres consecutivos en una fila
        /// </summary>
        /// <param name="fila">Fila donde buscar</param>
        /// <param name="cantidad">Cantidad de asientos consecutivos necesarios</param>
        /// <returns>Columna inicial donde empiezan los asientos consecutivos, -1 si no se encuentran</returns>
        public int BuscarAsientosConsecutivos(int fila, int cantidad)
        {
            if (!EsPosicionValida(fila, 0) || cantidad <= 0)
                return -1;

            for (int j = 0; j <= columnas - cantidad; j++)
            {
                bool consecutivos = true;
                for (int k = 0; k < cantidad; k++)
                {
                    if (asientos[fila, j + k] != LIBRE)
                    {
                        consecutivos = false;
                        break;
                    }
                }
                if (consecutivos)
                    return j;
            }
            return -1;
        }

        /// <summary>
        /// Reserva múltiples asientos consecutivos en una fila
        /// </summary>
        /// <param name="fila">Fila donde reservar</param>
        /// <param name="columnaInicial">Columna inicial</param>
        /// <param name="cantidad">Cantidad de asientos a reservar</param>
        /// <returns>True si la reserva fue exitosa</returns>
        public bool ReservarAsientosConsecutivos(int fila, int columnaInicial, int cantidad)
        {
            if (!EsPosicionValida(fila, columnaInicial) || cantidad <= 0)
                return false;

            if (columnaInicial + cantidad > columnas)
                return false;

            // Verificar que todos los asientos estén libres
            for (int j = columnaInicial; j < columnaInicial + cantidad; j++)
            {
                if (asientos[fila, j] != LIBRE)
                    return false;
            }

            // Reservar todos los asientos
            for (int j = columnaInicial; j < columnaInicial + cantidad; j++)
            {
                asientos[fila, j] = OCUPADO;
            }

            return true;
        }

        /// <summary>
        /// Obtiene la capacidad total de la sala
        /// </summary>
        /// <returns>Número total de asientos</returns>
        public int ObtenerCapacidadTotal()
        {
            return asientos != null ? filas * columnas : 0;
        }

        /// <summary>
        /// Obtiene el número de asientos libres
        /// </summary>
        /// <returns>Número de asientos libres</returns>
        public int ObtenerAsientosLibres()
        {
            if (asientos == null)
                return 0;

            int libres = 0;
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (asientos[i, j] == LIBRE)
                        libres++;
                }
            }
            return libres;
        }

        /// <summary>
        /// Obtiene el número de asientos ocupados
        /// </summary>
        /// <returns>Número de asientos ocupados</returns>
        public int ObtenerAsientosOcupados()
        {
            if (asientos == null)
                return 0;

            int ocupados = 0;
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (asientos[i, j] == OCUPADO)
                        ocupados++;
                }
            }
            return ocupados;
        }

        /// <summary>
        /// Crea una sala de ejemplo con algunas reservas preestablecidas
        /// </summary>
        /// <param name="filas">Número de filas</param>
        /// <param name="columnas">Número de columnas</param>
        /// <returns>True si se creó exitosamente</returns>
        public bool CrearSalaEjemplo(int filas, int columnas)
        {
            try
            {
                InicializarSala(filas, columnas);
                
                // Reservar algunos asientos de ejemplo
                var random = new Random();
                int reservasEjemplo = Math.Min(5, (filas * columnas) / 4);
                
                for (int i = 0; i < reservasEjemplo; i++)
                {
                    int fila = random.Next(0, filas);
                    int columna = random.Next(0, columnas);
                    if (asientos[fila, columna] == LIBRE)
                    {
                        asientos[fila, columna] = OCUPADO;
                    }
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
