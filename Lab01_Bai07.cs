using System;
using System.Linq;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai07 : Form
    {
        public Lab01_Bai07()
        {
            InitializeComponent();
        }

        private void btnXuLy_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu!");
                return;
            }

            var parts = input.Split(',');
            string ten = parts[0].Trim();
            double[] diem;

            try
            {
                diem = parts.Skip(1).Select(p => double.Parse(p.Trim())).ToArray();
            }
            catch
            {
                MessageBox.Show("Sai định dạng điểm!");
                return;
            }

            double tb = diem.Average();
            double max = diem.Max();
            double min = diem.Min();

            string loai = tb switch
            {
                >= 8 => "Giỏi",
                >= 6.5 => "Khá",
                >= 5 => "Trung bình",
                >= 3.5 => "Yếu",
                _ => "Kém"
            };

            lstKetQua.Items.Clear();
            lstKetQua.Items.Add($"Tên: {ten}");
            lstKetQua.Items.Add($"Điểm trung bình: {tb:F2}");
            lstKetQua.Items.Add($"Cao nhất: {max}");
            lstKetQua.Items.Add($"Thấp nhất: {min}");
            lstKetQua.Items.Add($"Xếp loại: {loai}");
        }
    }
}
