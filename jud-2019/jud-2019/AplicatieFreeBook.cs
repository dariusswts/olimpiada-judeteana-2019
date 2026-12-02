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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAutentificare_Click(object sender, EventArgs e)
        {
            LogareFreeBook f = new LogareFreeBook();
            f.Show();

        }

        private void btnInregistrare_Click(object sender, EventArgs e)
        {
            CreeazaContFreeBook f = new CreeazaContFreeBook();
            f.Show();
        }
    }
}
