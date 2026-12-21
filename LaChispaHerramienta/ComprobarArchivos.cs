using System.Diagnostics;

namespace LaChispaHerramienta
{
    internal static class ComprobarArchivos
    {
        public static void Ejecutar()
        {
            DialogResult r = MessageBox.Show(
                "Se va a comprobar los archivos del sistema (SFC).\n\n" +
                "• Puede tardar entre 10 y 20 minutos.\n" +
                "• Pedirá permisos de administrador.\n\n" +
                "¿Quieres continuar?",
                "La Chispa Herramienta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            Utilidades.Ejecutar(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/k sfc /scannow",
                UseShellExecute = true,
                Verb = "runas"
            });
        }
    }
}