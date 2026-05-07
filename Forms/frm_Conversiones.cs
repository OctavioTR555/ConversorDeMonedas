using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ConversorDeMonedas.Forms
{
    public partial class frm_Conversiones : Form
    {
        public List<string> MonedasSeleccionadas { get; private set; } = new List<string>();
        public frm_Conversiones(string moneda)
        {
            InitializeComponent();
            string[] todasLasMonedas = {
                "USD - Dolar estadounidense",
                "MXN - Peso mexicano",
                "CAD - Dolar canadiense",
                "EUR - Euro",
                "JPY - Yen japones"
            };
                        
            foreach (string m in todasLasMonedas)
            {
                if (m != moneda)
                {
                    clbMonedas.Items.Add(m);
                }
            }
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            MonedasSeleccionadas.Clear();
            foreach (object item in clbMonedas.CheckedItems)
                MonedasSeleccionadas.Add(item.ToString());
            Frm_principal principal = new Frm_principal(MonedasSeleccionadas);


            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnCancelar_Click(Object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        

    }
}
