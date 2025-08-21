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
    public partial class FormPPanjang : Form
    {
        public FormPPanjang()
        {
            InitializeComponent();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            //Membuat variabel panjang dan lebar untuk mengambil nilai yang
            //diinputkan oleh pengguna melalui komponen txtPanjang dan txtLebar
            int panjang = int.Parse(txtPanjang.Text);
            int lebar = int.Parse(txtLebar.Text);
            //Menghitung keliling dengan rumus (2 * panjang) + (2 * lebar)
            int keliling = (2 * panjang) + (2 * lebar);
            //Menampilkan keliling ke dalam txtKeliling
            txtKeliling.Text = keliling.ToString();
            //Menghitung luas dengan rumus panjang * lebar
            int luas = panjang * lebar;
            //Menampilkan luas ke dalam txtLuas
            txtLuas.Text = luas.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Menampilkan dialog konfirmasi keluar dari aplikasi
            DialogResult jawab = MessageBox.Show("Tutup aplikasi?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
            //Jika pengguna mengklik tombol "Yes"
            if (jawab == DialogResult.Yes)
            {
                //Maka tutup aplikasi
                Application.Exit();
            }
            //Jika tidak, kembali ke aplikasi
            return;
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            new FormUtama().Show();
            this.Hide();
        }
    }
}
