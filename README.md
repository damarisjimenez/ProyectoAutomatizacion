# Objetivos Babel 2025 - Proyecto de Automatización - Gestión de Empleados
## Encargada: Damaris Jiménez Peña.

## Descripción del proyecto
Este proyecto automatiza un flujo completo de la página demo **OrangeHRM**, específicamente del proceso de agregar un nuevo empleado y buscarlo en la lista.

## Herramientas utilizadas

- **IDE:** Visual Studio 2022.
- **Lenguaje:** C#.
- **Automatización:** Playwright.
- **Reportería:** ExtentReports.
- **Repositorio:** GitHub.

## Requisitos
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0).
- Navegador compatible con Playwright.
- Visual Studio o cualquier editor compatible con C#.

## Detalles de página demo
- **URL:** [OrangeHRM Demo](https://opensource-demo.orangehrmlive.com/)
- **Usuario:** 'Admin'
- **Contraseña:** 'admin123'

## Flujo completo automatizado (paso a paso)
- Ingreso al sistema con las credenciales de administrador.
- Navegación al módulo PIM.
- Agregar un nuevo empleado (datos de nombre y adjuntar foto de perfil).
- Guardar los datos del empleado y validar mensaje de éxito.
- Buscar el empleado agregado en el paso anterior en la lista.
- Validar que en la lista de resultados exista el empleado agregado anteriormente.

## Resultados esperados
- Se ingresa al sistema con credenciales correctamente.
- Se crea un nuevo empleado correctamente.
- El empleado agregado se busca por nombre y aparece en la lista de empleados correctamente.
- Se genera el reporte HTML con evidencia de los pasos y capturas en pasos importantes.

## Notas:
- Las capturas son tomadas en pasos relevantes para no sobrecargar.
- Los selectores están basados en la versión demo de OrangeHRM, podrían requerir cambios si cambia la UI.
