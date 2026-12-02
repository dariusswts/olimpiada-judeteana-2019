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
    public partial class MeniuFreeBook : Form
    {
        public MeniuFreeBook()
        {
            InitializeComponent();
        }

        private void MeniuFreeBook_Load(object sender, EventArgs e)
        {
            dgvCartiImprumutate.Columns.Add("index", "Index");
            dgvCartiImprumutate.Columns.Add("titlu", "Titlu");
            dgvCartiImprumutate.Columns.Add("autor", "Autor");
            dgvCartiImprumutate.Columns.Add("dataImprumut", "Data imprumut");
            dgvCartiImprumutate.Columns.Add("dataDisponibilitate", "Data disponibilitate");
            dgvCartiImprumutate.Rows.Add(1, "Ciuleandra", "Liviu Rebreanu", "30.03.2019", "29.04.2019");

            dgvCartiImprumutate.Rows.Add(2, "Ion", "Liviu Rebreanu", "14.02.2019", "16.03.2019");

            dgvCartiImprumutate.Rows.Add(3, "Marele Gatsby", "F. Scott Fitzgerald", "20.02.2019", "22.03.2019");
            lblDisponibilitate.Text = "Disponibilitate imprumut: 1/3";
        }
    }
}
