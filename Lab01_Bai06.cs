using System;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai06 : Form
    {
        public Lab01_Bai06()
        {
            InitializeComponent();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            int ngay = (int)numNgay.Value;
            int thang = (int)numThang.Value;

            string cung = GetZodiac(ngay, thang);
            lblKetQua.Text = $"Cung hoàng đạo của bạn là: {cung}";
        }

        private string GetZodiac(int d, int m)
        {
            return (m, d) switch
            {
                (3, >= 21) or (4, <= 20) => "Bạch Dương ",
                (4, >= 21) or (5, <= 21) => "Kim Ngưu ",
                (5, >= 22) or (6, <= 21) => "Song Tử ",
                (6, >= 22) or (7, <= 22) => "Cự Giải ",
                (7, >= 23) or (8, <= 22) => "Sư Tử ",
                (8, >= 23) or (9, <= 23) => "Xử Nữ ",
                (9, >= 24) or (10, <= 23) => "Thiên Bình ",
                (10, >= 24) or (11, <= 22) => "Bọ Cạp ",
                (11, >= 23) or (12, <= 21) => "Nhân Mã ",
                (12, >= 22) or (1, <= 20) => "Ma Kết ",
                (1, >= 21) or (2, <= 19) => "Bảo Bình ",
                (2, >= 20) or (3, <= 20) => "Song Ngư ",
                _ => "Không xác định"
            };
        }
    }
}
