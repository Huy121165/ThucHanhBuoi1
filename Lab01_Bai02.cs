using System;
using System.Windows.Forms;
using ThucHanhBuoi1;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai02 : Form
    {
        public Lab01_Bai02()
        {
            InitializeComponent();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            double a, b, c;

            // Kiểm tra dữ liệu nhập vào có hợp lệ hay không
            if (!double.TryParse(txtSoThuNhat.Text, out a) ||
                !double.TryParse(txtSoThuHai.Text, out b) ||
                !double.TryParse(txtSoThuBa.Text, out c))
            {
                MessageBox.Show("Vui lòng nhập 3 số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double max = a, min = a;

            // Tìm số lớn nhất
            if (b > max) max = b;
            if (c > max) max = c;

            // Tìm số nhỏ nhất
            if (b < min) min = b;
            if (c < min) min = c;

            txtSoLonNhat.Text = max.ToString();
            txtSoNhoNhat.Text = min.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSoThuNhat.Clear();
            txtSoThuHai.Clear();
            txtSoThuBa.Clear();
            txtSoLonNhat.Clear();
            txtSoNhoNhat.Clear();
            txtSoThuNhat.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtSoThuHai_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoNhoNhat_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
