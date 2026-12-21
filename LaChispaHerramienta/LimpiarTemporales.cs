using System.Runtime.InteropServices;

namespace LaChispaHerramienta
{
    internal static class LimpiarTemporales
    {
        public static async Task Ejecutar()
        {
            try
            {
                List<FileInfo> temporales = await Task.Run(BuscarTemporales);

                var papelera = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
                bool papeleraLeida = SHQueryRecycleBin(null, ref papelera) == 0;
                long enPapelera = papeleraLeida ? papelera.i64NumItems : 0;

                if (temporales.Count == 0 && enPapelera == 0)
                {
                    Utilidades.Avisar(papeleraLeida
                        ? "No hay nada que limpiar."
                        : "No hay temporales que limpiar. No se ha podido leer la papelera.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    temporales.Count + " archivos temporales encontrados.\n" +
                    enPapelera + " elementos en la papelera.\n\n" +
                    "¿Borrarlos definitivamente?",
                    "La Chispa Herramienta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (respuesta != DialogResult.Yes) return;

                int borrados = await Task.Run(() => Borrar(temporales));

                string estadoPapelera = "sin cambios";
                if (enPapelera > 0)
                    estadoPapelera = SHEmptyRecycleBin(IntPtr.Zero, null, 7) == 0 ? "vaciada" : "no se pudo vaciar";

                Utilidades.Avisar(
                    "Temporales borrados: " + borrados + " de " + temporales.Count + ".\n" +
                    "(Los que están en uso se conservan.)\n" +
                    "Papelera: " + estadoPapelera + ".");
            }
            catch (Exception ex)
            {
                Utilidades.Avisar("Error al limpiar: " + ex.Message);
            }
        }

        private static List<FileInfo> BuscarTemporales()
        {
            var opciones = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.ReparsePoint
            };

            DateTime limite = DateTime.Now.AddHours(-24);

            return new DirectoryInfo(Path.GetTempPath())
                .EnumerateFiles("*", opciones)
                .Where(f => f.LastWriteTime < limite && f.CreationTime < limite)
                .ToList();
        }

        private static int Borrar(List<FileInfo> archivos)
        {
            int borrados = 0;
            foreach (FileInfo archivo in archivos)
            {
                try { archivo.Delete(); borrados++; }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return borrados;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SHQUERYRBINFO
        {
            public int cbSize;
            public long i64Size;
            public long i64NumItems;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHQueryRecycleBin(string? ruta, ref SHQUERYRBINFO info);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBin(IntPtr ventana, string? ruta, uint opciones);
    }
}