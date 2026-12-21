using System.Diagnostics;
using System.Text;

namespace LaChispaHerramienta
{
    internal static class RepararWindows
    {
        public static async Task<bool> Ejecutar()
        {
            DialogResult r = MessageBox.Show(
                "Se va a reparar Windows (DISM RestoreHealth).\n\n" +
                "• Puede tardar entre 15 y 40 minutos.\n" +
                "• No cierres la ventana negra hasta que termine.\n" +
                "• Pedirá permisos de administrador.\n\n" +
                "¿Quieres continuar?",
                "La Chispa Herramienta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (r != DialogResult.Yes) return false;

            string bat = Path.Combine(Path.GetTempPath(), "chispa_restore.bat");
            string resultado = Path.Combine(Path.GetTempPath(), "chispa_restore.txt");

            try
            {
                File.Delete(resultado);
                File.WriteAllText(bat,
                    "@echo off\r\n" +
                    "DISM /Online /Cleanup-Image /RestoreHealth\r\n" +
                    "echo %errorlevel% > \"%~dp0chispa_restore.txt\"\r\n" +
                    "pause\r\n",
                    Encoding.ASCII);

                using Process? p = Process.Start(new ProcessStartInfo
                {
                    FileName = bat,
                    UseShellExecute = true,
                    Verb = "runas"
                });
                if (p == null) return false;

                await p.WaitForExitAsync();

                bool leido = File.Exists(resultado)
                    && int.TryParse(File.ReadAllText(resultado).Trim(), out int codigo);
                int cod = leido ? int.Parse(File.ReadAllText(resultado).Trim()) : -1;

                if (leido && cod == 0)
                {
                    Utilidades.Avisar("Reparación terminada. Ahora puedes pulsar la comprobación de archivos (SFC).");
                    return true;
                }

                MostrarAyudaWindowsUpdate();
                return false;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                Utilidades.Avisar("No se concedieron permisos de administrador.");
                return false;
            }
            catch (Exception ex)
            {
                Utilidades.Avisar("Error al reparar: " + ex.Message);
                return false;
            }
        }

        private static void MostrarAyudaWindowsUpdate()
        {
            DialogResult r = MessageBox.Show(
                "La reparación no se pudo completar. Prueba esto, en orden:\n\n" +
                "1. Abre Windows Update, pulsa \"Buscar actualizaciones\" e instala todo lo pendiente.\n" +
                "2. Reinicia el PC.\n" +
                "3. Vuelve a pulsar el botón rojo.\n\n" +
                "Si sigue fallando, en Windows 11 prueba: Configuración > Sistema > Recuperación > " +
                "\"Corregir problemas con Windows Update\" > \"Reinstalar ahora\" " +
                "(el nombre puede variar según tu versión).\n\n" +
                "¿Abrir Windows Update ahora?",
                "La Chispa Herramienta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r == DialogResult.Yes)
            {
                Utilidades.Ejecutar(new ProcessStartInfo
                {
                    FileName = "ms-settings:windowsupdate",
                    UseShellExecute = true
                });
            }
        }
    }
}