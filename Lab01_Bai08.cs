using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai08 : Form
    {
        private List<string> monAn = new List<string> { "Cơm tấm", "Phở", "Bún bò", "Hủ tiếu", "Mì xào" };
        private Random rnd = new Random();

        public Lab01_Bai08()
        {
            InitializeComponent();
        }

        private void Lab01_Bai08_Load(object sender, EventArgs e)
        {
            CapNhat();
        }

        private void CapNhat()
        {
            lstMonAn.DataSource = null;
            lstMonAn.DataSource = new List<string>(monAn);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string mon = txtMon.Text.Trim();
            if (string.IsNullOrEmpty(mon)) return;
            monAn.Add(mon);
            txtMon.Clear();
            CapNhat();
        }

        private void btnAnGi_Click(object sender, EventArgs e)
        {
            if (monAn.Count == 0)
            {
                MessageBox.Show("Không có món nào trong danh sách!");
                return;
            }
            int index = rnd.Next(monAn.Count);
            lblKetQua.Text = "👉 Hôm nay ăn: " + monAn[index];
        }
    }
}
