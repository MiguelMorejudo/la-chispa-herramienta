namespace LaChispaHerramienta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Text = "La Chispa Herramienta v" + Application.ProductVersion + " (Proyecto personal)";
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // La ventana ocupará un 55 % del alto de la pantalla
            float f = Screen.FromControl(this).WorkingArea.Height * 0.55f / Height;
            f = Math.Clamp(f, 0.8f, 1.6f);

            var letras = Todos(this).Select(c => (control: c, letra: c.Font)).ToList();
            Scale(new SizeF(f, f));
            foreach (var (control, letra) in letras)
                control.Font = new Font(letra.FontFamily, letra.Size * f, letra.Style);

            CenterToScreen();
        }

        private static IEnumerable<Control> Todos(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                yield return c;
                foreach (Control hijo in Todos(c)) yield return hijo;
            }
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