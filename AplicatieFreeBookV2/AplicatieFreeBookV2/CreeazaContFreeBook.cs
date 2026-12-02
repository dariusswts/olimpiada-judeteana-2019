using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicatieFreeBookV2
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
                MessageBox.Show("Introdu numele !");
            }
            if (txtEmail.Text == "")
            {
                MessageBox.Show("Introdu email-ul !");
            }
            if (txtPrenume.Text == "")
            {
                MessageBox.Show("Introdu prenumele !");
            }
            if (txtParola.Text == "")
            {
                MessageBox.Show("Introdu  Parola !");
            }
            if (txtConfirmare.Text == "")
            {
                MessageBox.Show("Introdu parola Confirmata !");
            }
        }
    }
}
