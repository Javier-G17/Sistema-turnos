# Sistema de Gestión de Turnos Médicos (`TurnosApp`)

Aplicación de escritorio en **C# / Windows Forms (.NET 11 Windows)** orientada a la gestión de citas médicas en una clínica, aplicando **Programación Orientada a Objetos (POO)**, **estructuras de datos estáticas**, **manejo de eventos**, **validación de entradas**, **control de excepciones** y **persistencia local en JSON**.

---

## Estructura del repositorio

El proyecto fue reorganizado separando la documentación en la raíz y el código fuente junto con los archivos de compilación dentro de la carpeta `turnos_app/`:

```text
Sistema turnos/
├── README.md
└── turnos_app/
    ├── .gitignore
    ├── turnosapp.csproj
    ├── Program.cs
    ├── FormLogin.cs
    ├── FormPrincipal.cs
    ├── GestorClinica.cs
    ├── TurnoPaciente.cs
    └── UsuarioSistema.cs
```

---

## Requisitos previos

- **Sistema operativo:** Windows
- **SDK:** [.NET 11.0 SDK](https://dotnet.microsoft.com/download) (incluye `Microsoft.WindowsDesktop.App` para Windows Forms)

---

## Cómo ejecutar el programa

1. Clona o descarga este repositorio y abre una terminal dentro de la carpeta del proyecto (`turnos_app`):
   ```bash
   cd turnos_app
   ```
2. Restaura las dependencias y compila el proyecto:
   ```bash
   dotnet restore
   dotnet build
   ```
3. Ejecuta la aplicación:
   ```bash
   dotnet run
   ```
   *(También puedes iniciar directamente el ejecutable generado en `turnos_app\bin\Debug\net11.0-windows\turnosapp.exe`.)*

---

## Inicio de sesión y perfiles de usuario

Al iniciar la aplicación se abre la ventana de inicio de sesión (`FormLogin`), adaptable a distintos tamaños de pantalla y centrada al maximizarse. Selecciona el perfil e ingresa las credenciales correspondientes:

| Perfil | Usuario | Contraseña | Permisos principales |
| :--- | :--- | :--- | :--- |
| **Administrador** | `admin` | `admin123` | Registrar turnos, eliminar pacientes, consultar por criterio, ver recaudación, ver matriz de disponibilidad, generar reporte matricial y ver registro de eventos. |
| **Personal Médico** | `medico` | `medico123` | Ver agenda completa, filtrar turnos prioritarios, consultar por cédula o especialidad, revisar citas en la matriz de disponibilidad y generar reporte matricial. |

- Al presionar **Salir del Sistema** o cerrar la ventana principal (`FormPrincipal`), la aplicación regresa a la ventana de inicio de sesión conservando los turnos guardados.
- Para cerrar completamente la aplicación, presiona **Salir** en la ventana de inicio de sesión.

---

## Arquitectura y características técnicas

### 1. Programación Orientada a Objetos (POO) y encapsulamiento
- **`TurnoPaciente`** (`turnos_app/TurnoPaciente.cs`): clase entidad con atributos privados (`_cedula`, `_nombreCompleto`, `_especialidad`, `_edad`, `_valorConsulta`, `_jornada`, `_esPrioritario`, `_indiceDia`, `_indiceHorario`) expuestos mediante propiedades públicas con validación en sus descriptores `set`.
- **`GestorClinica`** (`turnos_app/GestorClinica.cs`): clase gestora que administra los arreglos estáticos, reglas de negocio, persistencia en `turnos_clinica.json` y publicación de eventos de dominio (`TurnoRegistrado`, `TurnoEliminado`, `DisponibilidadActualizada`).
- **`UsuarioSistema` y `GestorAutenticacion`** (`turnos_app/UsuarioSistema.cs`): modelan el usuario autenticado, su rol (`RolUsuario`) y la validación de credenciales.
- **`FormLogin` y `FormPrincipal`** (`turnos_app/FormLogin.cs`, `turnos_app/FormPrincipal.cs`): interfaces gráficas en Windows Forms conectadas a los eventos de dominio y eventos propios de UI (`Click`, `CheckedChanged`, `SelectedIndexChanged`, `KeyDown`, `CellDoubleClick`, `Resize`, `FormClosing`).

### 2. Tipos de estructuras utilizadas para la resolución del problema

#### a) Estructuras de datos estáticas (arreglos)
- **Arreglo unidimensional (vector) de objetos (`TurnoPaciente[]`):** `_turnos` con capacidad fija de `80` cupos (`5` días × `16` franjas horarias), administrado con el índice de control `_cantidadTurnos` y compactación manual por desplazamiento al eliminar un registro.
- **Matriz bidimensional rectangular (`bool[,]`):** `_disponibilidad` de dimensiones `5 × 16` (`Lunes` a `Viernes` × franjas de 30 minutos entre `08:00 - 12:00` y `14:00 - 18:00`), donde `true` representa cupo libre y `false` ocupado, permitiendo consulta directa en tiempo constante por `[indiceDia, indiceHorario]`.
- **Arreglos estáticos auxiliares (`string[]`, `CuentaDemo[]`, `TurnoPersistido[]`):** arreglos fijos de solo lectura para días (`DiasSemana`), franjas horarias (`HorariosAtencion`), especialidades (`Especialidades`: `Medicina General`, `Medicina Familiar`, `Odontología`, `Pediatría`, `Psicología`, `Traumatología`) y cuentas (`Cuentas`), además de arreglos dimensionados dinámicamente en consultas filtradas y serialización JSON.

#### b) Estructuras de modelado y tipos en C#
- **Clases (`class` / `sealed class` / `static class`):** separación por responsabilidades entre entidad (`TurnoPaciente`), lógica de dominio (`GestorClinica`), sesión (`UsuarioSistema`, `GestorAutenticacion`), punto de entrada (`Program`), formularios (`FormLogin`, `FormPrincipal`) y argumentos de eventos (`TurnoRegistradoEventArgs`, `TurnoEliminadoEventArgs`, `DisponibilidadActualizadaEventArgs` derivados de `EventArgs`).
- **Enumeración (`enum`):** `RolUsuario` (`Administrador`, `PersonalMedico`) para restringir acciones y vistas según el perfil autenticado.
- **Registros (`record` y `readonly record struct`):** `TurnoPersistido` (`private sealed record`) para mapear objetos hacia/desde `System.Text.Json`, y `CuentaDemo` (`private readonly record struct`) para almacenar credenciales de demostración de forma inmutable.
- **Tuplas de valor (`(string Dia, string Horario)`):** usadas en `ObtenerEtiquetaTurno` para devolver de manera compacta el par día-horario correspondiente a una celda de la matriz.

#### c) Estructuras de soporte e interfaz gráfica (Windows Forms)
- **`AutoCompleteStringCollection`:** `_sugerenciasEspecialidad` en `FormPrincipal` para autocompletado en el cuadro de búsqueda al filtrar por especialidad.
- **`StringBuilder` (`System.Text`):** ensamblado eficiente del texto del reporte matricial diario y total de cupos.
- **Estructuras visuales de presentación:** tablas (`DataGridView` para el listado de turnos y la matriz visual de disponibilidad), lista de eventos (`ListBox`), pestañas (`TabControl`) y cuadrículas de diseño (`TableLayoutPanel`).

#### d) Estructuras de control, flujo y eventos
- **Estructuras iterativas (`while`, `for` simples y `for` anidados):** ciclo principal de reingreso tras cerrar sesión (`while (true)` en `Program.cs`), búsquedas lineales, filtrados, copias y compactación sobre `_turnos`, y recorridos por filas y columnas sobre `_disponibilidad`.
- **Estructuras condicionales (`if/else` y expresión `switch`):** validación de horarios/jornadas, permisos por rol y selección de criterio de búsqueda (`criterio switch` en `ConsultarTurnos`).
- **Eventos y delegados (`EventHandler<TEventArgs>`):** comunicación desacoplada entre `GestorClinica` y `FormPrincipal` mediante `TurnoRegistrado`, `TurnoEliminado` y `DisponibilidadActualizada`.

### 3. Tipos de datos y conversiones explícitas
- **Texto (`string`):** cédula, nombres completos y especialidad médica.
- **Entero (`int`):** edad del paciente, índices de matriz e índice de control (`int.Parse`).
- **Real (`decimal`):** valor monetario de la consulta ingresado manualmente (`decimal.Parse` con `CultureInfo.InvariantCulture`).
- **Carácter (`char`):** inicial de jornada (`'M'` Mañana / `'T'` Tarde).
- **Lógico (`bool`):** condición de atención prioritaria (`true` / `false`) y estado de disponibilidad en la matriz.

### 4. Validación y control de excepciones
- Captura explícita mediante bloques `try-catch` de `FormatException`, `OverflowException`, `IndexOutOfRangeException`, `ArgumentException` (incluyendo `ArgumentOutOfRangeException`) e `InvalidOperationException`, informando al usuario mediante `MessageBox` sin interrumpir la ejecución del sistema, además de recuperación limpia ante errores al cargar `turnos_clinica.json`.
