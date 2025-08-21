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
    public partial class FormPersegi : Form
    {
        public FormPersegi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int pjgSisi = int.Parse(txtSisi.Text);

            int keliling = 4 * pjgSisi;
            int luas = pjgSisi * pjgSisi;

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
