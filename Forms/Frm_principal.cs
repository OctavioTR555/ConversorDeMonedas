using ConversorDeMonedas.Forms;

namespace ConversorDeMonedas
{
    public partial class Frm_principal : Form
    {

        public Frm_principal()
        {
            InitializeComponent();
            cmbMoneda.Items.Add("USD - Dolar estadounidense");
            cmbMoneda.Items.Add("MXN - Peso mexicano");
            cmbMoneda.Items.Add("CAD - Dolar canadiense");
            cmbMoneda.Items.Add("EUR - Euro");
            cmbMoneda.Items.Add("JPY - Yen japones");

        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            frm_Conversiones nuevo = new frm_Conversiones();
        }
    }
}
