using System;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai03 : Form
    {
        public Lab01_Bai03()
        {
            InitializeComponent();
        }

        private void btnDocSo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSo.Text))
                {
                    MessageBox.Show("Vui lòng nhập số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSo.Focus();
                    return;
                }

                int so = int.Parse(txtSo.Text.Trim());

                if (so < 0 || so > 9)
                {
                    MessageBox.Show("Vui lòng nhập số từ 0 đến 9!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSo.Focus();
                    return;
                }

                string ketQua = "";

                switch (so)
                {
                    case 0:
                        ketQua = "Không";
                        break;
                    case 1:
                        ketQua = "Một";
                        break;
                    case 2:
                        ketQua = "Hai";
                        break;
                    case 3:
                        ketQua = "Ba";
                        break;
                    case 4:
                        ketQua = "Bốn";
                        break;
                    case 5:
                        ketQua = "Năm";
                        break;
                    case 6:
                        ketQua = "Sáu";
                        break;
                    case 7:
                        ketQua = "Bảy";
                        break;
                    case 8:
                        ketQua = "Tám";
                        break;
                    case 9:
                        ketQua = "Chín";
                        break;
                }

                txtKetQua.Text = ketQua;
            }
            catch (FormatException)
            {
                MessageBox.Show("Dữ liệu nhập vào không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSo.Clear();
            txtKetQua.Clear();
            txtSo.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}