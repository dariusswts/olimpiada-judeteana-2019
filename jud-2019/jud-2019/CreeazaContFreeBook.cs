using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jud_2019
{
    public partial class CreeazaContFreeBook : Form
    {
        public CreeazaContFreeBook()
        {
            InitializeComponent();
        }

        private void btnInregistrare_Click(object sender, EventArgs e)
        {
            if (txtNume.Text == "")
            {
                MessageBox.Show("Numele este obligatoriu!");
            }
            else if (txtPrenume.Text == "")
            {
                MessageBox.Show("Prenumele este obligatoriu!");
            }
            else if (txtParola.Text == "")
            {
                MessageBox.Show("Parola este obligatorie!");
            }
            else if (txtParola.Text != txtConfirmare.Text)
            {
                MessageBox.Show("Parolele nu coincid!");
            }
            else
            {
                MessageBox.Show("Date corecte!");
            }

        }
    }
}
