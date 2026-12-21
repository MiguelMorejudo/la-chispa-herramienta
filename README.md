# La Chispa Herramienta

Herramienta para limpiar y actualizar los archivos de tu ordenador personal de manera rápida y sencilla.

> Proyecto personal. Sin soporte garantizado.

## Qué hace

1. **Actualizar programas:** ejecuta `winget upgrade --all` en una ventana visible.
2. **Limpiar papelera y temporales:** borra los temporales de más de 24 horas y vacía la papelera. Pide confirmación antes.
3. **Comprobar Windows:** analiza el sistema con DISM (`ScanHealth`).
4. **Reparar Windows:** repara con DISM (`RestoreHealth`). Se activa solo si el análisis encuentra algo reparable.
5. **Reparar archivos de sistema:** ejecuta `sfc /scannow`.

## Requisitos

- Windows 10 u 11 de 64 bits.
- `winget` instalado (viene con "Instalador de aplicación", de Microsoft Store).
- Permisos de administrador para los botones 3, 4 y 5.

## Avisos

- La limpieza **vacía la papelera definitivamente**.
- Windows puede mostrar "Windows protegió su PC" porque el programa no está firmado. Pulsa **Más información > Ejecutar de todas formas**.
- Los botones 4 y 5 están aún en pruebas.

## Historial de versiones

- **v1.0 (21/12/2026):** primera versión con los cinco botones.

© 2026 Miguel Morejudo