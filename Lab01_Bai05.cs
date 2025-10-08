using System;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai05 : Form
    {
        public Lab01_Bai05()
        {
            InitializeComponent();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtA.Text, out double A))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho A!");
                txtA.Focus();
                return;
            }

            if (!double.TryParse(txtB.Text, out double B))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho B!");
                txtB.Focus();
                return;
            }

            txtTong.Text = (A + B).ToString();
            txtHieu.Text = (A - B).ToString();
            txtTich.Text = (A * B).ToString();
            txtThuong.Text = (B != 0) ? (A / B).ToString("0.###") : "Không chia được";
            txtLuyThua.Text = Math.Pow(A, B).ToString("0.###");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtTong.Clear();
            txtHieu.Clear();
            txtTich.Clear();
            txtThuong.Clear();
            txtLuyThua.Clear();
            txtA.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
