namespace Contador
{
    public partial class FormularioPrincipal: Form
    {
        public FormularioPrincipal()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            Form Contador;
            Contador = new Formulariosecundario();
            Contador.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
