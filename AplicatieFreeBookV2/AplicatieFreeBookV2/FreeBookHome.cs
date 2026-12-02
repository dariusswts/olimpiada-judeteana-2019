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
    public partial class FreeBookHome : Form
    {
        public FreeBookHome()
        {
            InitializeComponent();
        }

        private void btnInregistrare_Click(object sender, EventArgs e)
        {
            CreeazaContFreeBook f=new CreeazaContFreeBook();
            f.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LogareFreeBook f=new LogareFreeBook();
            f.Show();
        }
    }
}
