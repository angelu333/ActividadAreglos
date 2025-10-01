# Práctica de Arreglos - Aplicación de Escritorio C#

## Descripción
Aplicación de escritorio desarrollada en C# con Windows Forms que implementa **9 ejercicios** fundamentales sobre arreglos y matrices:

### Ejercicios Originales:
1. **Contar Ceros en Arreglo**: Cuenta cuántos ceros aparecen en cada renglón del arreglo
2. **Cuadrado Mágico**: Verifica si una matriz es un cuadrado mágico
3. **Operaciones con Matrices**: Realiza operaciones básicas entre matrices (suma, resta, multiplicación, división)
4. **Matriz Identidad**: Trabajo con matrices identidad
5. **Cálculo 5x10**: Operaciones específicas con matrices 5x10
6. **Análisis de Ventas**: Análisis de datos de ventas

### Ejercicios Nuevos (Alta Complejidad):
7. **Análisis de Calificaciones**: Procesamiento estadístico completo de calificaciones de alumnos
8. **Lógica de Buscaminas**: Simulación del algoritmo de cálculo de minas adyacentes
9. **Sistema de Reserva de Asientos**: Sistema completo de gestión de reservas para salas

## Características Técnicas

### Arquitectura
- **Patrón**: Programación Orientada a Objetos
- **Framework**: .NET 6.0 Windows Forms
- **Lenguaje**: C# 10.0
- **Estructura**: Separación de responsabilidades con capas Models y Forms

### Validaciones Implementadas
- ✅ Validación de entrada de datos numéricos decimales
- ✅ Manejo de excepciones personalizado
- ✅ Validación de formato de matrices
- ✅ Prevención de división por cero
- ✅ Validación de dimensiones de matrices para operaciones

### Nomenclatura Estandarizada
- **Botones**: `btn[Accion]` (ej: `btnCalcular`, `btnLimpiar`)
- **Etiquetas**: `lbl[Descripcion]` (ej: `lblTitulo`, `lblResultado`)
- **Formularios**: `frm[Nombre]` (ej: `frmPrincipal`, `frmSumaArreglos`)
- **Cajas de texto**: `txt[Proposito]` (ej: `txtNumeros`, `txtMatriz1`)

## Estructura del Proyecto

```
PracticaArreglos/
├── Forms/
│   ├── frmPrincipal.cs              # Menú principal
│   ├── frmContarCeros.cs            # Ejercicio 1
│   ├── frmCuadradoMagico.cs         # Ejercicio 2
│   └── frmOperacionesMatrices.cs    # Ejercicio 3
├── Models/
│   ├── ArregloOperaciones.cs        # Lógica para contar ceros en arreglos
│   ├── CuadradoMagico.cs           # Lógica para cuadrados mágicos
│   └── OperacionesMatrices.cs       # Lógica para operaciones con matrices
└── Program.cs                       # Punto de entrada
```

## Ejercicios Implementados

### Ejercicios Originales (1-6)

#### Ejercicio 1: Contar Ceros en Arreglo
- **Entrada**: Números como strings (uno por línea o separados por comas)
- **Proceso**: Cuenta cuántos ceros aparecen en cada renglón del arreglo
- **Salida**: Conteo de ceros por renglón y total general
- **Ejemplo**: `02576, 00038, 29634` → Renglón 1: 1 cero, Renglón 2: 3 ceros, Renglón 3: 0 ceros

#### Ejercicio 2: Cuadrado Mágico
- **Entrada**: Matriz cuadrada de números
- **Proceso**: Verifica si la suma de filas, columnas y diagonales es igual
- **Salida**: Confirmación si es cuadrado mágico y todas las sumas
- **Tamaños soportados**: 3x3, 4x4, 5x5
- **Ejemplo incluido**: Matriz 3x3 clásica

#### Ejercicio 3: Operaciones con Matrices
- **Entrada**: Dos matrices en formato `1,2;3,4`
- **Operaciones**: Suma, Resta, Multiplicación, División elemento por elemento
- **Proceso**: Validación de dimensiones y cálculo según operación
- **Salida**: Matriz resultado formateada

#### Ejercicios 4-6: Matriz Identidad, Cálculo 5x10, Análisis de Ventas
- Implementaciones específicas para diferentes tipos de operaciones con matrices

### Ejercicios Nuevos de Alta Complejidad (7-9)

#### Ejercicio 7: Análisis de Calificaciones
- **Entrada**: Matriz de calificaciones (filas=alumnos, columnas=parciales)
- **Proceso**: 
  - Cálculo de promedios por alumno
  - Identificación de promedios más alto y más bajo
  - Conteo de calificaciones reprobadas (< 7.0)
  - Distribución por rangos (0-4.9, 5.0-5.9, 6.0-6.9, 7.0-7.9, 8.0-8.9, 9.0-10.0)
- **Salida**: Estadísticas completas y análisis detallado
- **Características**: Interfaz con DataGridView, validación de calificaciones (0-10), generación de ejemplos

#### Ejercicio 8: Lógica de Buscaminas
- **Entrada**: Dimensiones del tablero (3x3 a 20x20) y número de minas
- **Proceso**:
  - Creación de tablero con minas colocadas aleatoriamente
  - Cálculo de minas adyacentes para cada celda (8 direcciones)
  - Algoritmo de búsqueda en 8 direcciones (horizontal, vertical, diagonal)
- **Salida**: Tablero completo con minas (*) y números de minas adyacentes
- **Características**: Visualización con colores, estadísticas del tablero, explicación de la lógica

#### Ejercicio 9: Sistema de Reserva de Asientos
- **Entrada**: Dimensiones de la sala (3x3 a 20x30) y operaciones de reserva
- **Proceso**:
  - Gestión de estado de asientos (Libre/Ocupado)
  - Reserva de asientos individuales y consecutivos
  - Búsqueda automática de asientos consecutivos disponibles
  - Liberación de asientos reservados
- **Salida**: Estado actualizado de la sala con estadísticas de ocupación
- **Características**: Interfaz visual con colores, validación de disponibilidad, generación de ejemplos

## Instrucciones de Uso

### Requisitos del Sistema
- Windows 10 o superior
- .NET 6.0 Runtime
- Visual Studio 2022 (para desarrollo)

### Compilación y Ejecución
```bash
# Clonar el repositorio
git clone [url-del-repositorio]

# Navegar al directorio
cd PracticaArreglos

# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run
```

### Uso de la Aplicación

1. **Menú Principal**: Selecciona el ejercicio deseado
2. **Ejercicio 1**: 
   - Ingresa números (uno por línea o separados por comas)
   - Presiona "Calcular" para contar los ceros en cada renglón
3. **Ejercicio 2**:
   - Selecciona el tamaño de la matriz
   - Llena las celdas con números
   - Presiona "Verificar" para validar si es cuadrado mágico
4. **Ejercicio 3**:
   - Ingresa las matrices usando formato `fila1;fila2`
   - Selecciona la operación deseada
   - Visualiza el resultado

## Características de Diseño

### Interfaz de Usuario
- **Colores**: Esquema profesional con colores diferenciados por función
- **Tipografía**: Arial para legibilidad óptima
- **Layout**: Diseño intuitivo y centrado
- **Responsividad**: Formularios de tamaño fijo para consistencia

### Experiencia de Usuario
- Botones de ejemplo para facilitar pruebas
- Mensajes de error descriptivos
- Funcionalidad de limpiar campos
- Validación en tiempo real

## Extensibilidad

El proyecto está preparado para futuras expansiones:
- Arquitectura modular permite agregar nuevos ejercicios fácilmente
- Clases de modelo reutilizables
- Patrón de diseño consistente para nuevos formularios

## Contribución

Para agregar nuevos ejercicios:
1. Crear nueva clase en `Models/` con la lógica
2. Crear nuevo formulario en `Forms/`
3. Agregar botón en `frmPrincipal`
4. Seguir las convenciones de nomenclatura establecidas

## Autor
Desarrollado como práctica académica de programación orientada a objetos con C# y Windows Forms.