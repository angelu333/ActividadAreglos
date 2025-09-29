# Práctica de Arreglos - Aplicación de Escritorio C#

## Descripción
Aplicación de escritorio desarrollada en C# con Windows Forms que implementa tres ejercicios fundamentales sobre arreglos y matrices:

1. **Contar Ceros en Arreglo**: Cuenta cuántos ceros aparecen en cada renglón del arreglo
2. **Cuadrado Mágico**: Verifica si una matriz es un cuadrado mágico
3. **Operaciones con Matrices**: Realiza operaciones básicas entre matrices (suma, resta, multiplicación, división)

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

### Ejercicio 1: Contar Ceros en Arreglo
- **Entrada**: Números como strings (uno por línea o separados por comas)
- **Proceso**: Cuenta cuántos ceros aparecen en cada renglón del arreglo
- **Salida**: Conteo de ceros por renglón y total general
- **Ejemplo**: `02576, 00038, 29634` → Renglón 1: 1 cero, Renglón 2: 3 ceros, Renglón 3: 0 ceros

### Ejercicio 2: Cuadrado Mágico
- **Entrada**: Matriz cuadrada de números
- **Proceso**: Verifica si la suma de filas, columnas y diagonales es igual
- **Salida**: Confirmación si es cuadrado mágico y todas las sumas
- **Tamaños soportados**: 3x3, 4x4, 5x5
- **Ejemplo incluido**: Matriz 3x3 clásica

### Ejercicio 3: Operaciones con Matrices
- **Entrada**: Dos matrices en formato `1,2;3,4`
- **Operaciones**: Suma, Resta, Multiplicación, División elemento por elemento
- **Proceso**: Validación de dimensiones y cálculo según operación
- **Salida**: Matriz resultado formateada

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