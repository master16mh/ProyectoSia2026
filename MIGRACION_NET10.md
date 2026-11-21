# Migración de ProyectoSia2026 a .NET 10

## Cambios incluidos

- Los seis proyectos apuntan a `net10.0`.
- Entity Framework Core usa `10.0.15` en los proyectos BD y Server; se conserva SQL Server, InMemory y Tools.
- Blazor WebAssembly usa `Microsoft.AspNetCore.Components.WebAssembly` `10.0.15` en el proyecto cliente.
- El servidor usa `Microsoft.AspNetCore.Components.WebAssembly.Server` `10.0.15`.
- Swagger conserva `Swashbuckle.AspNetCore` `11.0.1`, que declara soporte para `net10.0`.
- Se conservan la solución, las referencias entre proyectos, las migraciones existentes y los cambios de código que estaban pendientes en la carpeta original.

## Incorporar en la carpeta original

Este ZIP contiene el árbol fuente completo preparado en una copia. Para evitar sobreescribir cambios posteriores, compará los archivos `.csproj` antes de copiar los cambios a `D:\Proyectos C#\ProyectoSia2026(sin terminar)`.

## Restaurar, auditar y compilar

Desde la carpeta de la solución:

```powershell
dotnet restore .\ProyectoSia2026.sln
dotnet list .\ProyectoSia2026.sln package --vulnerable --include-transitive
dotnet build .\ProyectoSia2026.sln
```

En esta revisión, `dotnet restore` no pudo conectarse a `https://api.nuget.org/v3/index.json` (NU1301), así que la compilación completa no se pudo validar. El proyecto `ProyectoSia2026.Shared` sí compiló correctamente. Las páginas de NuGet consultadas listan EF Core 10.0.15 y Blazor 10.0.15 como paquetes `net10.0`; Swagger 11.0.1 declara `net10.0`. NuGet no mostró avisos de vulnerabilidad para esas versiones consultadas; la auditoría definitiva de dependencias transitivas debe ejecutarse con `dotnet list package --vulnerable` tras restaurar.

## Agregar una migración nueva

La carpeta `ProyectoSia2026.BD\Migrations` ya contiene una migración llamada `Inicio`; no vuelvas a crear `InitialCreate`. Después de restaurar y compilar, desde la raíz de la solución ejecutá:

```powershell
dotnet ef migrations add NombreDeLaNuevaMigracion --project .\ProyectoSia2026.BD\ProyectoSia2026.BD.csproj --startup-project .\ProyectoSia2026.Server\ProyectoSia2026.Server\ProyectoSia2026.Server.csproj --context AppDbContext
```

Revisá los archivos nuevos antes de aplicar cambios a la base de datos. Para aplicar la migración, primero confirmá que la cadena de conexión apunta a la base correcta y luego ejecutá `dotnet ef database update` con los mismos parámetros `--project`, `--startup-project` y `--context`.
