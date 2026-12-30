using System.Diagnostics;
using System.Text.Json;

namespace LaChispaHerramienta
{
    internal static class BuscarActualizacion
    {
        private const string Usuario = "MiguelMorejudo";
        private const string Repositorio = "la-chispa-herramienta";
        private const string SufijoViejo = ".chispaold";

        public static async Task Ejecutar(bool forzar)
        {
            try
            {
                if (!forzar)
                {
                    await Task.Delay(3000); // da tiempo a que se cierre la versión anterior
                    BorrarViejos();
                }

                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                http.DefaultRequestHeaders.UserAgent.ParseAdd("LaChispaHerramienta");

                string json = await http.GetStringAsync(
                    "https://api.github.com/repos/" + Usuario + "/" + Repositorio + "/releases?per_page=1");

                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement lista = doc.RootElement;

                if (lista.GetArrayLength() == 0)
                {
                    if (forzar) Utilidades.Avisar("Todavía no hay versiones publicadas.");
                    return;
                }

                JsonElement ultima = lista[0];
                string etiqueta = ultima.GetProperty("tag_name").GetString() ?? "";

                if (!Nueva(etiqueta))
                {
                    if (forzar) Utilidades.Avisar("Ya tienes la última versión.");
                    return;
                }

                DialogResult r = MessageBox.Show(
                    "Hay una versión nueva: " + etiqueta + ".\n\n¿Quieres instalarla ahora? " +
                    "El programa se reiniciará solo.",
                    "La Chispa Herramienta", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (r == DialogResult.Yes) await Instalar(ultima);
            }
            catch (Exception ex)
            {
                if (forzar) Utilidades.Avisar("No se pudo comprobar: " + ex.Message);
            }
        }

        private static async Task Instalar(JsonElement release)
        {
            string nombre = "", url = "";
            foreach (JsonElement a in release.GetProperty("assets").EnumerateArray())
            {
                string n = a.GetProperty("name").GetString() ?? "";
                if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    nombre = Path.GetFileName(n);
                    url = a.GetProperty("browser_download_url").GetString() ?? "";
                    break;
                }
            }

            // Solo descarga de tu propio repositorio
            if (!url.StartsWith("https://github.com/" + Usuario + "/" + Repositorio + "/"))
            {
                Utilidades.Avisar("La versión publicada no tiene un .exe válido.");
                return;
            }

            Form ventana = Application.OpenForms[0]!;
            ventana.Enabled = false;
            ventana.UseWaitCursor = true;

            try
            {
                string actual = Environment.ProcessPath!;
                string carpeta = Path.GetDirectoryName(actual)!;
                string destino = Path.Combine(carpeta, nombre);
                string temporal = destino + ".descarga";

                using (var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) })
                {
                    http.DefaultRequestHeaders.UserAgent.ParseAdd("LaChispaHerramienta");
                    byte[] datos = await http.GetByteArrayAsync(url);
                    await File.WriteAllBytesAsync(temporal, datos);
                }

                File.Move(actual, actual + SufijoViejo, true);
                File.Move(temporal, destino, true);

                Process.Start(new ProcessStartInfo(destino) { UseShellExecute = true });
                Application.Exit();
            }
            catch (Exception ex)
            {
                ventana.Enabled = true;
                ventana.UseWaitCursor = false;
                Utilidades.Avisar("No se pudo actualizar: " + ex.Message);
            }
        }

        private static void BorrarViejos()
        {
            try
            {
                string carpeta = Path.GetDirectoryName(Environment.ProcessPath)!;
                foreach (string f in Directory.GetFiles(carpeta, "*" + SufijoViejo))
                    File.Delete(f);
            }
            catch { }
        }

        private static bool Nueva(string etiqueta)
        {
            if (!Version.TryParse(etiqueta.TrimStart('v', 'V'), out Version? nueva)) return false;
            if (!Version.TryParse(Application.ProductVersion.Split('+')[0], out Version? actual)) return false;
            return Normalizar(nueva) > Normalizar(actual);
        }

        private static Version Normalizar(Version v)
        {
            return new Version(v.Major, Math.Max(v.Minor, 0), Math.Max(v.Build, 0));
        }
    }
}