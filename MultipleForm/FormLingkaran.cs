using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultipleForm
{
    public partial class FormLingkaran : Form
    {
        public FormLingkaran()
        {
            InitializeComponent();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            const double phi = 3.14;

            double jariJari = double.Parse(txtJari.Text);

            double keliling = 2 * phi * jariJari;
            double luas = phi * jariJari * jariJari;

            txtKeliling.Text = keliling.ToString();
            txtLuas.Text = luas.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin melanjutkan?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Tindakan yang akan diambil jika pengguna memilih Ya
                Application.Exit();
            }
            return;
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            new FormUtama().Show();
            this.Hide();
        }
    }
}
