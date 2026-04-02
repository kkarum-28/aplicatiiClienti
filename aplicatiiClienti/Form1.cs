using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aplicatiiClienti
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string parola = txtParola.Text;

            if(!File.Exists("Autentificare.txt"))
            {
                MessageBox.Show("Fisierul nu exista");
                return;
            }

            var linii = File.ReadAllLines("Autentificare.txt");
            foreach(var linie in linii)
            {
                var parts = linie.Split(',');
                if(parts.Length==2 && parts[0] == user && parts[1]==parola)
                {
                    FormMagazin f = new FormMagazin();
                    f.Show();
                    this.Hide();
                    return;
                }
            }
            MessageBox.Show("date incorecte");
        }
    }
}
