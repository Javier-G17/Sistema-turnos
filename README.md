# Sistema de Gestión de Turnos Médicos (`TurnosApp`)

Aplicación de escritorio en **C# / Windows Forms (.NET 11 Windows)** orientada a la gestión de citas médicas en una clínica, aplicando **Programación Orientada a Objetos (POO)**, **estructuras de datos estáticas**, **manejo de eventos**, **validación de entradas**, **control de excepciones** y **persistencia local en JSON**.

---

## Estructura del repositorio

El proyecto separa la documentación en la raíz y organiza el código fuente dentro de `turnos_app/` aplicando una arquitectura en capas con separación de responsabilidades:

```text
Sistema turnos/
├── README.md
└── turnos_app/
    ├── .gitignore
    ├── turnosapp.csproj
    ├── Program.cs                              # Composition Root (inyección de dependencias)
    ├── Domain/                                 # Entidades, enumeraciones, catálogos, eventos y contratos
    │   ├── Catalogos/CatalogoClinica.cs
    │   ├── Entities/
    │   │   ├── TurnoPaciente.cs
    │   │   └── UsuarioSistema.cs
    │   ├── Enums/
    │   │   ├── CriterioBusqueda.cs
    │   │   └── RolUsuario.cs
    │   ├── Events/ClinicaEvents.cs
    │   └── Interfaces/
    │       ├── IAutenticacionService.cs
    │       ├── IGestorClinica.cs
    │       └── IRepositorioTurnos.cs
    ├── Application/                            # Casos de uso, DTOs y servicios de aplicación
    │   ├── DTOs/ResumenTurnos.cs
    │   └── Services/
    │       ├── GestorClinica.cs
    │       └── ReporteClinicaService.cs
    ├── Infrastructure/                         # Implementaciones concretas de persistencia y seguridad
    │   ├── Persistence/RepositorioTurnosJson.cs
    │   └── Security/AutenticacionDemoService.cs
    └── Presentation/                           # Interfaz gráfica modular en Windows Forms
        ├── Controls/
        │   ├── PanelPersonalMedicoControl.cs
        │   ├── PanelRegistroAdminControl.cs
        │   ├── TabEventosControl.cs
        │   ├── TabMatrizControl.cs
        │   └── TabTurnosControl.cs
        ├── Forms/
        │   ├── FormLogin.cs
        │   └── FormPrincipal.cs
        └── Helpers/UiStyles.cs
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

### 1. Arquitectura en capas, POO y separación de responsabilidades
- **Capa de Dominio (`turnos_app/Domain/`):**
  - `TurnoPaciente` (`Domain/Entities/TurnoPaciente.cs`): entidad con atributos privados (`_cedula`, `_nombreCompleto`, `_especialidad`, `_edad`, `_valorConsulta`, `_jornada`, `_esPrioritario`, `_indiceDia`, `_indiceHorario`) expuestos mediante propiedades públicas con validación en `set`.
  - `UsuarioSistema` (`Domain/Entities/UsuarioSistema.cs`) y `RolUsuario` (`Domain/Enums/RolUsuario.cs`): modelado de sesión y perfil.
  - `CriterioBusqueda` (`Domain/Enums/CriterioBusqueda.cs`): enumeración tipada para consultas (`Cedula`, `Especialidad`).
  - `CatalogoClinica` (`Domain/Catalogos/CatalogoClinica.cs`): catálogos estáticos de días, horarios y especialidades.
  - `ClinicaEvents` (`Domain/Events/ClinicaEvents.cs`): jerarquía `TurnoEventArgs` junto a `TurnoRegistradoEventArgs`, `TurnoEliminadoEventArgs` y `DisponibilidadActualizadaEventArgs`.
  - Contratos (`Domain/Interfaces/`): `IGestorClinica`, `IRepositorioTurnos` e `IAutenticacionService` para invertir dependencias y facilitar pruebas o cambios de almacenamiento/autenticación.
- **Capa de Aplicación (`turnos_app/Application/`):**
  - `GestorClinica` (`Application/Services/GestorClinica.cs`): implementa `IGestorClinica`, administra el vector estático y la matriz de disponibilidad, valida reglas de negocio, publica eventos y delega la persistencia a `IRepositorioTurnos`.
  - `ReporteClinicaService` (`Application/Services/ReporteClinicaService.cs`) y `ResumenTurnos` (`Application/DTOs/ResumenTurnos.cs`): calculan totales/recaudación y construyen el reporte matricial fuera de la UI.
- **Capa de Infraestructura (`turnos_app/Infrastructure/`):**
  - `RepositorioTurnosJson` (`Infrastructure/Persistence/RepositorioTurnosJson.cs`): implementa `IRepositorioTurnos` usando `System.Text.Json` y `turnos_clinica.json`.
  - `AutenticacionDemoService` (`Infrastructure/Security/AutenticacionDemoService.cs`): implementa `IAutenticacionService` con credenciales locales de demostración.
- **Capa de Presentación (`turnos_app/Presentation/`):**
  - `FormLogin` y `FormPrincipal` (`Presentation/Forms/`): reciben sus dependencias por constructor; `FormPrincipal` orquesta controles modulares (`PanelRegistroAdminControl`, `PanelPersonalMedicoControl`, `TabTurnosControl`, `TabMatrizControl`, `TabEventosControl` en `Presentation/Controls/`) y estilos centralizados (`Presentation/Helpers/UiStyles.cs`), desuscribiendo eventos de dominio al cerrarse.
- **Composition Root (`turnos_app/Program.cs`):** ensambla e inyecta las implementaciones concretas hacia la interfaz gráfica.

### 2. Tipos de estructuras utilizadas para la resolución del problema

#### a) Estructuras de datos estáticas (arreglos)
- **Arreglo unidimensional (vector) de objetos (`TurnoPaciente[]`):** `_turnos` con capacidad fija de `80` cupos (`5` días × `16` franjas horarias), administrado con el índice de control `_cantidadTurnos` y compactación manual por desplazamiento al eliminar un registro.
- **Matriz bidimensional rectangular (`bool[,]`):** `_disponibilidad` de dimensiones `5 × 16` (`Lunes` a `Viernes` × franjas de 30 minutos entre `08:00 - 12:00` y `14:00 - 18:00`), donde `true` representa cupo libre y `false` ocupado, permitiendo consulta directa en tiempo constante por `[indiceDia, indiceHorario]`.
- **Arreglos estáticos auxiliares (`string[]`, `CuentaDemo[]`, `TurnoPersistido[]`):** arreglos fijos de solo lectura para días (`DiasSemana`), franjas horarias (`HorariosAtencion`), especialidades (`Especialidades`: `Medicina General`, `Medicina Familiar`, `Odontología`, `Pediatría`, `Psicología`, `Traumatología`) y cuentas (`Cuentas`), además de arreglos dimensionados dinámicamente en consultas filtradas y serialización JSON.

#### b) Estructuras de modelado y tipos en C#
- **Interfaces (`interface`):** contratos `IGestorClinica`, `IRepositorioTurnos` e `IAutenticacionService` para desacoplar la lógica de negocio, la persistencia y la autenticación.
- **Clases y herencia (`class` / `abstract class` / `sealed class` / `static class`):** separación por responsabilidades entre entidad (`TurnoPaciente`), lógica de dominio (`GestorClinica`), reportes (`ReporteClinicaService`), infraestructura (`RepositorioTurnosJson`, `AutenticacionDemoService`), sesión (`UsuarioSistema`), catálogos (`CatalogoClinica`), estilos (`UiStyles`), punto de entrada (`Program`), formularios (`FormLogin`, `FormPrincipal`), controles modulares (`UserControl`) y jerarquía de eventos (`TurnoEventArgs` con `TurnoRegistradoEventArgs`, `TurnoEliminadoEventArgs` y `DisponibilidadActualizadaEventArgs`).
- **Enumeraciones (`enum`):** `RolUsuario` (`Administrador`, `PersonalMedico`) para control de acceso por perfil y `CriterioBusqueda` (`Cedula`, `Especialidad`) para consultas tipadas.
- **Registros (`record` y `readonly record struct`):** `TurnoPersistido` (`private sealed record`) para mapear objetos hacia/desde `System.Text.Json`, `CuentaDemo` (`private readonly record struct`) para credenciales de demostración y `ResumenTurnos` (`public readonly record struct`) para transportar métricas de agenda y recaudación.
- **Tuplas de valor (`(string Dia, string Horario)`, `(int IndiceDia, int IndiceHorario)`, `(CriterioBusqueda Criterio, string Valor)`):** usadas en `ObtenerEtiquetaTurno` y eventos de comunicación entre los controles modulares y `FormPrincipal`.

#### c) Estructuras de soporte e interfaz gráfica (Windows Forms)
- **`AutoCompleteStringCollection`:** `_sugerenciasEspecialidad` en `TabTurnosControl` para autocompletado en el cuadro de búsqueda al filtrar por especialidad.
- **`StringBuilder` (`System.Text`):** ensamblado eficiente del reporte matricial dentro de `ReporteClinicaService`.
- **Estructuras visuales y controles modulares (`UserControl`):** `PanelRegistroAdminControl`, `PanelPersonalMedicoControl`, `TabTurnosControl`, `TabMatrizControl` y `TabEventosControl`, apoyados en `DataGridView`, `ListBox`, `TabControl` y `TableLayoutPanel`.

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
