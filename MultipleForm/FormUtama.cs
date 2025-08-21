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
    public partial class FormUtama : Form
    {
        public FormUtama()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormUtama_Load(object sender, EventArgs e)
        {

        }

        private void btnSegi_Click(object sender, EventArgs e)
        {
            new FormSegitiga().Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin melanjutkan?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Tindakan yang akan diambil jika pengguna memilih Ya
                Application.Exit();
            }
            return;
        }

        private void btnPersegi_Click(object sender, EventArgs e)
        {
            new FormPersegi().Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new FormLingkaran().Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new FormPPanjang().Show();
            this.Hide();
        }
    }
}
