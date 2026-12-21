using System.Diagnostics;
using System.Text.Json;

namespace LaChispaHerramienta
{
    internal static class BuscarActualizacion
    {
        // Cambia estos dos si tu usuario o repositorio se llaman distinto
        private const string Usuario = "MiguelMorejudo";
        private const string Repositorio = "la-chispa-herramienta";

        private static readonly string ArchivoFecha = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LaChispaHerramienta", "ultima_comprobacion.txt");

        public static async Task Ejecutar(bool forzar)
        {
            try
            {
                if (!forzar && !Toca()) return;

                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                http.DefaultRequestHeaders.UserAgent.ParseAdd("LaChispaHerramienta");

                string json = await http.GetStringAsync(
                    "https://api.github.com/repos/" + Usuario + "/" + Repositorio + "/releases?per_page=1");

                GuardarFecha();

                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement lista = doc.RootElement;

                if (lista.GetArrayLength() == 0)
                {
                    if (forzar) Utilidades.Avisar("Todavía no hay versiones publicadas.");
                    return;
                }

                JsonElement ultima = lista[0];
                string etiqueta = ultima.GetProperty("tag_name").GetString() ?? "";
                string enlace = ultima.GetProperty("html_url").GetString() ?? "";

                if (Nueva(etiqueta))
                {
                    DialogResult r = MessageBox.Show(
                        "Hay una versión nueva: " + etiqueta + ".\n\n¿Quieres abrir la página de descarga?",
                        "La Chispa Herramienta", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    // Solo abre enlaces de github.com
                    if (r == DialogResult.Yes && enlace.StartsWith("https://github.com/"))
                        Process.Start(new ProcessStartInfo(enlace) { UseShellExecute = true });
                }
                else if (forzar)
                {
                    Utilidades.Avisar("Ya tienes la última versión.");
                }
            }
            catch (Exception ex)
            {
                if (forzar) Utilidades.Avisar("No se pudo comprobar: " + ex.Message);
            }
        }

        private static bool Toca()
        {
            try
            {
                if (!File.Exists(ArchivoFecha)) return true;
                if (!DateTime.TryParse(File.ReadAllText(ArchivoFecha), out DateTime ultima)) return true;
                return (DateTime.Now - ultima).TotalDays >= 30;
            }
            catch { return true; }
        }

        private static void GuardarFecha()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ArchivoFecha)!);
                File.WriteAllText(ArchivoFecha, DateTime.Now.ToString("o"));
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