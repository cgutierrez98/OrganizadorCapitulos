# OrganizadorCapitulos

Aplicación de escritorio en **Windows Forms (.NET 9)** para explorar múltiples carpetas de vídeo, analizar nombres de episodios, consultar metadatos oficiales en **TMDB** y renombrar/organizar capítulos y subtítulos de forma segura con historial **Deshacer / Rehacer**.

## Funcionalidades principales

- **Carga recursiva multi-carpeta**: selecciona varias carpetas o unidades evitando errores por directorios sin permisos.
- **Vista previa en tiempo real**: comprueba el nombre final (`Serie - S01E01 - Título.ext`) antes de modificar el disco.
- **Modos de renombrado**:
  - *Mantener estructura*: incrementa automáticamente el número de capítulo tras cada guardado.
  - *Cambiar estructura*: conserva el número editado manualmente.
- **Análisis inteligente (IA + fallback local)**:
  - Utiliza `Python/ai_service.py` si Python está instalado en el sistema.
  - Incluye un parser local por expresiones regulares (`RegexFilenameParser`) que funciona sin dependencias externas.
- **Integración con TMDB**: busca series con selector interactivo, descarga títulos de episodios (español con respaldo en inglés) y prueba la conexión desde **Configuración**.
- **Configuración segura**: la API Key de TMDB se almacena cifrada localmente mediante **Windows DPAPI** (`ProtectedData`).
- **Subtítulos asociados**: renombra y mueve automáticamente archivos `.srt`, `.ass`, `.ssa`, `.vtt` y `.sub` vinculados a cada vídeo.
- **Deshacer / Rehacer y cancelación**: historial seguro mediante patrón Command, soporte de renombrado por cambio de mayúsculas en Windows y cancelación con reversión automática.

## Requisitos

- Windows 10 / 11
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- *(Opcional)* Python 3 en `PATH` para usar `Python/ai_service.py`
- *(Opcional)* API Key v3 de [TMDB](https://www.themoviedb.org/settings/api) para descargar títulos de episodios

## Compilación, ejecución y pruebas

```powershell
# Restaurar y compilar toda la solución
dotnet build organizadorCapitulos.sln

# Ejecutar las pruebas unitarias
dotnet test organizadorCapitulos.sln --no-build --verbosity normal

# Ejecutar la aplicación WinForms
dotnet run --project apps/OrganizadorCapitulos.WinForms/OrganizadorCapitulos.WinForms.csproj
```

## Estructura del proyecto

```text
organizadorCapitulos.sln
├── .github/workflows/dotnet-desktop.yml
├── apps/
│   └── OrganizadorCapitulos.WinForms/
│       ├── Assets/Logo.ico
│       ├── Forms/                  # Formularios WinForms y comparador natural
│       ├── Python/ai_service.py    # Analizador auxiliar en Python
│       ├── Program.cs              # Punto de entrada y contenedor DI
│       └── src/
│           ├── Core/               # Entidades, enums, excepciones e interfaces
│           ├── Application/        # Comandos, estrategias, parser y FileOrganizerService
│           └── Infrastructure/     # FileRepository, TmdbMetadataService, PythonAIService, DPAPI
└── tests/
    └── OrganizadorCapitulos.Tests/ # Pruebas unitarias con xUnit y Moq
```
