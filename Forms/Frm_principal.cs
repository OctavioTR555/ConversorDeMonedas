using ConversorDeMonedas.Forms;
using System.Runtime.Intrinsics.X86;
using System.Xml.Serialization;

namespace ConversorDeMonedas
{
    public partial class Frm_principal : Form
    {
        List<string> monedasSelect;

        public Frm_principal(List<string> monedasSelect)
        {
            this.monedasSelect = monedasSelect;
        }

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
            //Conversiones(monedasSelect);

            frm_Conversiones nuevo = new frm_Conversiones(monedaSeleccionada);
            gbConversiones.Controls.Clear();
            posY = 40;

            if (nuevo.ShowDialog() == DialogResult.OK)
            {

                monedasSelect = nuevo.MonedasSeleccionadas;

                gbConversiones.Controls.Clear();
                posY = 40;
            }
            foreach (string moneda in monedasSelect)
            {
                gbConversiones.Controls.Add(Crear_lbl(moneda));
                gbConversiones.Controls.Add(Crear_Txt(moneda,Conversion(monedaSeleccionada, moneda, txtMonto.Text).ToString("0.###"))); 
            }
        }
        
        private
        int posY = 40;
        private Label Crear_lbl(string nombre)
        {
            Label lbl = new Label();
            lbl.Text = nombre;
            lbl.Location = new Point(20, posY);
            lbl.AutoSize = true;
            return lbl;
        }
        private TextBox Crear_Txt(string moneda, string resultado)
        {
            TextBox txt = new TextBox();
            switch (moneda)
            {
                case "USD - Dolar estadounidense":
                    txt.Text = $"$ {resultado}";
                    break;
                case "MXN - Peso mexicano":
                    txt.Text = $"$ {resultado}";
                    break;
                case "CAD - Dolar canadiense":
                    txt.Text = $"$ {resultado}";
                    break;
                case "EUR - Euro":
                    txt.Text = $"€ {resultado}";
                    break;
                case "JPY - Yen japones":
                    txt.Text = $"¥ {resultado}";
                    break;
            }
            txt.Location = new Point(230, posY);
            txt.Width = 120;
            txt.ReadOnly = true;
            posY += 50;
            return txt;
        }
        private double Conversion(string monSelect, string moneda, string monto)
        {
            double usd, mxn, cad, eur, jpy;
            double var = Convert.ToDouble(monto);
            
            if(monSelect == "USD - Dolar estadounidense")
            {
                if(moneda == "MXN - Peso mexicano")
                {
                    mxn = var * 17.38;
                    return mxn;
                }else if(moneda == "CAD - Dolar canadiense")
                {
                    cad = var * 1.36;
                    return cad;
                }else if(moneda == "EUR - Euro")
                {
                    eur = var * 0.86;
                    return eur;
                }else if(moneda == "JPY - Yen japones")
                {
                    jpy = var * 157.92;
                    return jpy;
                }
            }else if(monSelect == "MXN - Peso mexicano")
            {
                switch (moneda)
                {
                    case "USD - Dolar estadounidense":
                        usd = var * 0.06;
                        return usd;
                    case "CAD - Dolar canadiense":
                        cad = var * 0.08;
                        return cad;
                    case "EUR - Euro":
                        eur = var * 0.05;
                        return eur;
                    case "JPY - Yen japones":
                        jpy = var * 9.09;
                        return jpy;
                }
            }else if(monSelect == "CAD - Dolar canadiense")
            {
                switch (moneda)
                {
                    case "USD - Dolar estadounidense":
                        usd = var * 0.73;
                        return usd;
                    case "MXN - Peso mexicano":
                        mxn = var * 12.76;
                        return mxn;
                    case "EUR - Euro":
                        eur = var * 0.63;
                        return eur;
                    case "JPY - Yen japones":
                        jpy = var * 115.88;
                        return jpy;
                }
            }else if(monSelect == "EUR - Euro")
            {
                switch (moneda)
                {
                    case "USD - Dolar estadounidense":
                        usd = var * 1.17;
                        return usd;
                    case "MXN - Peso mexicano":
                        mxn = var * 20.32;
                        return mxn;
                    case "CAD - Dolar canadiense":
                        cad = var * 1.59;
                        return cad;
                    case "JPY - Yen japones":
                        jpy = var * 184.66;
                        return jpy;

                }
            }else if(monSelect == "JPY - Yen japones")
            {
                switch (moneda)
                {
                    case "USD - Dolar estadounidense":
                        usd = var * 0.0063;
                        return usd;
                    case "MXN - Peso mexicano":
                        mxn = var * 0.1101;
                        return mxn;
                    case "CAD - Dolar canadiense":
                        cad = var * 0.0086;
                        return cad;
                    case "EUR - Euro":
                        eur = var * 0.0054;
                        return eur;
                }
            }
            return 0;
        }
    }
}
