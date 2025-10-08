using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai01 : Form
    {
        public Lab01_Bai01()
        
        {
            InitializeComponent();
        }

        private void btnTinhTong_Click(object sender, EventArgs e)
        {
            lblKetQua.Text = ""; // Xóa kết quả cũ

            int so1, so2;

            // Kiểm tra dữ liệu nhập vào có phải là số nguyên không
            bool hopLe1 = int.TryParse(txtSo1.Text.Trim(), out so1);
            bool hopLe2 = int.TryParse(txtSo2.Text.Trim(), out so2);

            if (!hopLe1 || !hopLe2)
            {
                MessageBox.Show("Vui lòng nhập hai số nguyên hợp lệ!", "Lỗi dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Nếu hợp lệ -> tính tổng
            int tong = so1 + so2;
            lblKetQua.Text = $"Kết quả: {tong}";
        }
    }
}
