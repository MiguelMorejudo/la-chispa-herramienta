using System.Diagnostics;

namespace LaChispaHerramienta
{
    internal static class Utilidades
    {
        public static void Ejecutar(ProcessStartInfo info)
        {
            try { Process.Start(info); }
            catch (Exception ex) { Avisar("No se ha podido ejecutar: " + ex.Message); }
        }

        public static void Avisar(string mensaje)
        {
            MessageBox.Show(mensaje, "La Chispa Herramienta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}