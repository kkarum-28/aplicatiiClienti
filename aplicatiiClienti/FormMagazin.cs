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
    public partial class FormMagazin : Form
    {
        List<Button> toateButoanele = new List<Button>();
        Button butonSelectat = null;
        public FormMagazin()
        {
            InitializeComponent();
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            FormAdaugare f = new FormAdaugare();
            if(f.ShowDialog()==DialogResult.OK)
            {
                var eq = f.EchipamentCreat;
                Button b = new Button();
                b.Text = eq.Cod;
                b.Tag = eq;
                b.Click += Echipament_Click;

                toateButoanele.Add(b);

                switch(eq.Categorie)
                {
                    case "inot": flowInot.Controls.Add(b); break;
                    case "ciclism": flowCiclism.Controls.Add(b); break;
                    case "fotbal": flowFotbal.Controls.Add(b); break;
                }
            }
        }
        
        private void Echipament_Click(object sender, EventArgs e)
        {
            butonSelectat = sender as Button;
            propertyGrid1.SelectedObject = butonSelectat.Tag;
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (butonSelectat!=null)
            {
                if (flowInot.Controls.Contains(butonSelectat))
                    flowInot.Controls.Remove(butonSelectat);
                if (flowCiclism.Controls.Contains(butonSelectat))
                    flowCiclism.Controls.Remove(butonSelectat);
                if (flowFotbal.Controls.Contains(butonSelectat))
                    flowFotbal.Controls.Remove(butonSelectat);

                toateButoanele.Remove(butonSelectat);
                propertyGrid1.SelectedObject = null;
                butonSelectat = null;
            }
        }
    }
}
