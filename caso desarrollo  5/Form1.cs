namespace caso_desarrollo__5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            frmCredito  frmCredito= new frmCredito();
            frmCredito.Show();


        }

        private void btnContado_Click(object sender, EventArgs e)
        {
            frmContado frmContado = new frmContado();
            frmContado.Show();

        }
    }
}
