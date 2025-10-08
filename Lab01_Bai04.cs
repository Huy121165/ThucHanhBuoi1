using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai04 : Form
    {
        // Dữ liệu phim
        Dictionary<string, (int giaVeChuan, int[] phongChieu)> phimInfo = new();
        // Danh sách loại vé
        Dictionary<string, string[]> loaiVe = new();
        // Hệ số giá
        Dictionary<string, double> heSoGia = new();
        // Trạng thái ghế đã bán
        Dictionary<string, bool> gheDaBan = new();

        public Lab01_Bai04()
        {
            InitializeComponent();
        }

        private void Lab01_Bai04_Load(object sender, EventArgs e)
        {
            // Khởi tạo thông tin phim
            phimInfo = new Dictionary<string, (int, int[])>()
            {
                {"Đào, phở và piano", (45000, new int[]{1,2,3})},
                {"Mai", (100000, new int[]{2,3})},
                {"Gặp lại chị bầu", (70000, new int[]{1})},
                {"Tarot", (90000, new int[]{3})}
            };

            // Loại vé + ghế
            loaiVe = new Dictionary<string, string[]>()
            {
                {"Vé vớt", new string[]{"A1","A5","C1","C5"}},
                {"Vé thường", new string[]{"A2","A3","A4","C2","C3","C4"}},
                {"Vé VIP", new string[]{"B2","B3","B4"}}
            };

            // Hệ số giá
            heSoGia = new Dictionary<string, double>()
            {
                {"Vé vớt", 0.25},
                {"Vé thường", 1},
                {"Vé VIP", 2}
            };

            // Danh sách phim và phòng
            comboBoxPhim.Items.AddRange(phimInfo.Keys.ToArray());
            comboBoxPhong.Items.AddRange(new string[] { "1", "2", "3" });

            // Danh sách ghế
            foreach (var hang in new[] { "A", "B", "C" })
                for (int i = 1; i <= 5; i++)
                {
                    string ghe = $"{hang}{i}";
                    checkedListBoxGhe.Items.Add(ghe);
                    gheDaBan[ghe] = false;
                }
        }

        private void btnDatVe_Click(object sender, EventArgs e)
        {
            string tenKH = txtTenKH.Text.Trim();
            string phim = comboBoxPhim.Text;
            string phongStr = comboBoxPhong.Text;

            if (string.IsNullOrWhiteSpace(tenKH) || string.IsNullOrEmpty(phim) || string.IsNullOrEmpty(phongStr))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng, phim và phòng chiếu!");
                return;
            }

            int phong = int.Parse(phongStr);
            var gheChon = checkedListBoxGhe.CheckedItems.Cast<string>().ToList();

            if (gheChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế!");
                return;
            }

            var phimData = phimInfo[phim];
            if (!phimData.phongChieu.Contains(phong))
            {
                MessageBox.Show($"Phim '{phim}' không chiếu ở phòng {phong}!");
                return;
            }

            double tongTien = 0;

            foreach (var ghe in gheChon)
            {
                if (gheDaBan[ghe])
                {
                    MessageBox.Show($"Ghế {ghe} đã được bán rồi!");
                    return;
                }

                string loai = loaiVe.First(kv => kv.Value.Contains(ghe)).Key;
                tongTien += phimData.giaVeChuan * heSoGia[loai];
            }

            // Cập nhật ghế đã bán
            foreach (var ghe in gheChon)
                gheDaBan[ghe] = true;

            // Hiển thị kết quả
            string thongTin = $"{tenKH} - {phim} - Phòng {phong} - Ghế: {string.Join(", ", gheChon)} - Tổng tiền: {tongTien:#,##0}đ";
            listBoxKetQua.Items.Add(thongTin);

            MessageBox.Show("Đặt vé thành công!");
        }

        private void listBoxKetQua_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBoxGhe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
