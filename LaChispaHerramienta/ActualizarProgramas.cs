using System.Diagnostics;

namespace LaChispaHerramienta
{
    internal static class ActualizarProgramas
    {
        public static void Ejecutar()
        {
            Utilidades.Ejecutar(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/k winget upgrade --all",
                UseShellExecute = true
            });
        }
    }
}