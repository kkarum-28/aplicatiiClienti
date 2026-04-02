using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aplicatiiClienti
{
    public partial class FormAdaugare : Form
    {
        public Echipament EchipamentCreat { get; private set; }
        public FormAdaugare()
        {
            InitializeComponent();
        }

        private void btnSalvare_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCod.Text) ||
                string.IsNullOrWhiteSpace(txtProducator.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtNrbucati.Text) ||
                string.IsNullOrWhiteSpace(txtPret.Text) ||
                cmbCategorie.SelectedItem == null)
            {
                MessageBox.Show("toate campurile sunt obligatorii!");
                return;
            }

            if(!int.TryParse(txtNrbucati.Text, out int nrBucati)||nrBucati<=0)
            {
                MessageBox.Show("numarul de bucati trebuie sa fie un nr intreg pozitiv");
                return;
            }

            if(!double.TryParse(txtPret.Text, out double pret)||pret<=0)
            {
                MessageBox.Show("pretul trebuie sa fie > 0");
                return;
            }

            EchipamentCreat = new Echipament
            {
                Cod = txtCod.Text,
                Producator = txtProducator.Text,
                Model = txtModel.Text,
                Descriere = txtDescriere.Text,
                NrBucati = nrBucati,
                Pret = pret,
                Categorie = cmbCategorie.SelectedItem.ToString()
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
