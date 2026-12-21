using System.Diagnostics;
using System.Text;

namespace LaChispaHerramienta
{
    internal static class AnalizarWindows
    {
        public static async Task<bool> Ejecutar()
        {
            DialogResult r = MessageBox.Show(
                "Se va a analizar Windows.\n\n" +
                "• Puede tardar varios minutos.\n" +
                "• Pedirá permisos de administrador.\n\n" +
                "¿Quieres continuar?",
                "La Chispa Herramienta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return false;

            string salida = Path.Combine(Path.GetTempPath(), "chispa_scan.txt");

            try
            {
                File.Delete(salida);

                using Process? p = Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c DISM /Online /Cleanup-Image /ScanHealth > \"" + salida + "\" 2>&1",
                    UseShellExecute = true,
                    Verb = "runas",
                    WindowStyle = ProcessWindowStyle.Minimized
                });
                if (p == null) return false;

                await p.WaitForExitAsync();

                string t = File.Exists(salida)
                    ? File.ReadAllText(salida, Encoding.Latin1).ToLowerInvariant()
                    : "";

                if (t.Contains("no se ha detectado") || t.Contains("no component store corruption"))
                {
                    Utilidades.Avisar("Windows está sano. No hace falta reparar.");
                    return false;
                }
                if (t.Contains("not repairable") || t.Contains("no se puede reparar"))
                {
                    Utilidades.Avisar("Se han encontrado problemas que no se pueden reparar con esta herramienta.");
                    return false;
                }
                if (t.Contains("reparable") || t.Contains("repairable"))
                {
                    Utilidades.Avisar("Se han encontrado problemas que se pueden reparar.\nAhora puedes pulsar el botón rojo.");
                    return true;
                }

                Utilidades.Avisar("No se pudo completar el análisis. Reinicia el PC y vuelve a intentarlo.");
                return false;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                Utilidades.Avisar("No se concedieron permisos de administrador.");
                return false;
            }
            catch (Exception ex)
            {
                Utilidades.Avisar("Error al analizar: " + ex.Message);
                return false;
            }
        }
    }
}