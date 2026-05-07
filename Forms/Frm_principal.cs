using ConversorDeMonedas.Forms;
using System.Runtime.Intrinsics.X86;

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
            if (cmbMoneda.SelectedItem == null)
            {
                MessageBox.Show("Por favor selecciona una moneda");
                return;
            }

            string monedaSeleccionada = cmbMoneda.SelectedItem.ToString();
            Conversiones(float.Parse(txtMonto.Text));

            frm_Conversiones nuevo = new frm_Conversiones(monedaSeleccionada);
            nuevo.ShowDialog();
        }
        private void Conversiones(float moneda)
        {
            float usd = 0;
            float mxn = 0;
            float cad = 0;
            float eur = 0;
            float jpy = 0;
            switch (this.cmbMoneda.SelectedItem)
            {
                case "USD - Dolar estadounidense":
                    usd = moneda;
                    txtMonto.Text = usd.ToString();
                    mxn = moneda * 17.38f;
                    crear_lbl_txt("MXN - Peso",mxn.ToString());
                    cad = moneda * 1.36f;
                    crear_lbl_txt("CAD - Dolar", cad.ToString());
                    eur = moneda * 0.86f;
                    crear_lbl_txt("EUR - Euro", eur.ToString());
                    jpy = moneda * 157.92f;
                    crear_lbl_txt("JPY - Yen japones",jpy.ToString());

                    break;
                case "MXN - Peso mexicano":

                    break;
                case "CAD - Dolar canadiense":

                    break;
                case "JPY - Yen japones":

                    break;
            }
        }
        int posY = 142;
        private void crear_lbl_txt(string nombre, string resultado)
        {
            Label lbl = new Label();
            lbl.Text = nombre;
            lbl.Location = new Point(20, posY);
            lbl.AutoSize = true;

            TextBox txt = new TextBox();
            txt.Text = resultado;
            txt.Location = new Point(100, posY);
            txt.Width = 120;
            txt.ReadOnly = true;
            posY += 30;

        }
        
    }
}
