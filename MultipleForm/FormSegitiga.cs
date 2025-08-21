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
    public partial class FormSegitiga : Form
    {
        public FormSegitiga()
        {
            InitializeComponent();
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            new FormUtama().Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormSegitiga_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int alas = int.Parse(txtAlas.Text);
            int tinggi = int.Parse(txtTinggi.Text);

            double miring = double.Parse(txtMiring.Text);

            double keliling = alas + tinggi + miring; 
            double luas = 0.5 * alas * tinggi;

            txtLuas.Text = luas.ToString();
            txtKeliling.Text = keliling.ToString(); 

            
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
    }
}
