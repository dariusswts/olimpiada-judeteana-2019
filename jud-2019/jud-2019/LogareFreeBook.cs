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
    public partial class LogareFreeBook : Form
    {
        public LogareFreeBook()
        {
            InitializeComponent();
        }

        private void LogareFreeBook_Load(object sender, EventArgs e)
        {

        }

        private void btnLogare_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "dana@gmail.com" && txtParola.Text == "1234")
            {
                MeniuFreeBook f = new MeniuFreeBook();
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Eroare autentificare!");
                txtEmail.Clear();
                txtParola.Clear();
            }
        }
    }
}
