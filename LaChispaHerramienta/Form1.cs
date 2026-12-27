namespace LaChispaHerramienta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            labelVersion.Text = "Versión " + Application.ProductVersion;
            Text = "La Chispa Herramienta v" + Application.ProductVersion;
            PonerReparar(false);
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            await BuscarActualizacion.Ejecutar(false);
        }

        private void PonerReparar(bool activo)
        {
            button4.Enabled = activo;
            button4.BackColor = activo ? Color.Firebrick : Color.Gray;
            button4.ForeColor = activo ? Color.Yellow : Color.LightGray;
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            ActualizarProgramas.Ejecutar();

            MessageBox.Show(
                "Si la ventana negra pregunta si aceptas, escribe la letra que ponga junto a \"Sí\" y pulsa Enter.",
                "Actualizar programas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly);
        }

        private async void button2_Click(object? sender, EventArgs e)
        {
            button2.Enabled = false;
            await LimpiarTemporales.Ejecutar();
            button2.Enabled = true;
        }

        private async void button3_Click(object? sender, EventArgs e)
        {
            button3.Enabled = false;
            PonerReparar(false);
            bool reparable = await AnalizarWindows.Ejecutar();
            PonerReparar(reparable);
            button3.Enabled = true;
        }

        private async void button4_Click(object? sender, EventArgs e)
        {
            button4.Enabled = false;
            bool bien = await RepararWindows.Ejecutar();
            PonerReparar(!bien);
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            ComprobarArchivos.Ejecutar();
        }

        private async void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            await BuscarActualizacion.Ejecutar(true);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}