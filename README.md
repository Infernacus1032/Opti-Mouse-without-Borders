# Opti-Mouse-without-Borders (OptiMouse)

Versión **independiente y ligera** de *Mouse Without Borders*, separada de Microsoft PowerToys.
Controla varias computadoras Windows con un solo mouse y teclado, y comparte portapapeles y archivos entre ellas.

> Proyecto no oficial, sin relación con Microsoft. Está basado en el código abierto de
> [PowerToys](https://github.com/microsoft/PowerToys) (licencia MIT).

## Diferencias con el Mouse Without Borders de PowerToys

| | PowerToys | OptiMouse |
|---|---|---|
| Instalación | PowerToys completo (cientos de MB) | Carpeta portable (~183 MB) o ligera (~28 MB) |
| Inicio con Windows | Lo abría PowerToys | Se activa solo la primera vez; se puede quitar desde el menú del icono |
| Procesos en segundo plano | Runner de PowerToys + MWB + ayudante | Solo OptiMouse + ayudante del portapapeles |
| Telemetría | Sí | **No**, eliminada |
| Límite al copiar y pegar archivos | 100 MB | **Sin límite** (se comprueba el espacio libre en el PC destino) |
| Archivos de más de 2 GB | Fallaban (contador de 32 bits) | Corregido |
| Progreso al recibir archivos | Se actualizaba por cada MB | Máximo cada 0,5 s, con tamaño y % |
| Configuración | App de Configuración de PowerToys | Ventana clásica de MWB (icono en la bandeja) |

## Descargar la última versión compilada

Cada cambio en `main` se compila en Windows con GitHub Actions (gratis en repositorios públicos):

1. Abre la pestaña **Actions** del repositorio.
2. Entra en la ejecución más reciente de **Build** con el check verde.
3. En **Artifacts**, descarga la versión que quieras:

   | Artefacto | ¿Hay que instalar algo? | Tamaño |
   |---|---|---|
   | `OptiMouse-x64-portable` | **No.** Lleva .NET dentro: descomprimir y usar | ~72 MB zip, ~183 MB descomprimido |
   | `OptiMouse-x64-ligero` | Sí, el [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0), una sola vez | ~7 MB zip, ~28 MB descomprimido |

   Para PCs con procesador ARM usa los que dicen `arm64`.
4. Descomprime la carpeta en un lugar fijo, por ejemplo `C:\Programas\OptiMouse`.

## Requisitos

- Windows 10 (1809) o Windows 11.
- Solo para la versión *ligera*: [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64 o ARM64).

## Cómo probarlo

1. **Desactiva Mouse Without Borders en PowerToys** en todos los PCs (o cierra PowerToys).
   Los dos usan los mismos puertos de red (15100/15101) y no pueden funcionar a la vez.
2. Copia la carpeta de OptiMouse en **cada** PC y ejecuta `OptiMouse.exe`.
3. Aparece un icono en la bandeja del sistema. Desde ese momento OptiMouse **se inicia solo cada vez
   que entras a Windows**. Para desactivarlo: clic derecho en el icono → *Start with Windows*.
   Si mueves la carpeta, abre `OptiMouse.exe` una vez desde la nueva ubicación.
4. Abre el icono para emparejar los equipos con la clave de seguridad,
   igual que en el Mouse Without Borders original.

La configuración se guarda en `%LOCALAPPDATA%\OptiMouse\settings.json` y los registros en
`%LOCALAPPDATA%\OptiMouse\Logs`. La primera vez que se abre, OptiMouse importa la configuración
de Mouse Without Borders de PowerToys si la encuentra (equipos, distribución y clave).

## Compilar en tu PC (opcional)

Necesitas el [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0):

```powershell
dotnet publish src/OptiMouse/OptiMouse.csproj -c Release -r win-x64 --self-contained false -p:Platform=x64 -o publish
dotnet publish src/OptiMouse.Helper/OptiMouse.Helper.csproj -c Release -r win-x64 --self-contained false -p:Platform=x64 -o publish
```

## Estructura

- `src/OptiMouse` – programa principal (código de Mouse Without Borders).
- `src/OptiMouse.Helper` – ayudante que accede al portapapeles en la sesión del usuario.
- `src/Compat` – reemplazos mínimos de las bibliotecas de PowerToys que MWB necesitaba
  (configuración, registro de logs, políticas de grupo).

## Pendiente

- Reducir el tamaño de la versión ligera de ~28 MB a ~5 MB: 24 MB son `Microsoft.Windows.SDK.NET.dll`, que MWB usa solo
  para mover el cursor con la API `InputInjector`.
- Volver a permitir editar los atajos de teclado desde la ventana clásica (hoy se cambian en `settings.json`).
- Modo servicio (para usar OptiMouse en la pantalla de inicio de sesión): no está incluido todavía.
- *Window spanning*.
