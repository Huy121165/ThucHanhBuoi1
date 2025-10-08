using System;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class Lab01_Bai31 : Form
    {
        public Lab01_Bai31()
        {
            InitializeComponent();
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtSo.Text.Trim(), out long so))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                return;
            }

            if (so < 0 || so > 999999999999)
            {
                MessageBox.Show("Chỉ hỗ trợ số tối đa 12 chữ số!");
                return;
            }

            txtChu.Text = DocSo(so);
        }

        string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

        private string DocSo(long so)
        {
            if (so == 0) return "Không";
            string s = so.ToString();
            string result = "";
            int group = 0;

            while (s.Length > 0)
            {
                int len = Math.Min(3, s.Length);
                int start = s.Length - len;
                int block = int.Parse(s.Substring(start, len));
                s = s.Substring(0, start);

                string blockText = DocBaChuSo(block);
                if (block > 0)
                {
                    if (group == 1) blockText += " nghìn";
                    else if (group == 2) blockText += " triệu";
                    else if (group == 3) blockText += " tỷ";
                }

                result = blockText + " " + result;
                group++;
            }

            return result.Trim();
        }

        private string DocBaChuSo(int n)
        {
            int tram = n / 100;
            int chuc = (n % 100) / 10;
            int donvi = n % 10;
            string result = "";

            if (tram > 0)
                result += chuSo[tram] + " trăm ";
            if (chuc > 1)
            {
                result += chuSo[chuc] + " mươi ";
                if (donvi == 1) result += "mốt";
                else if (donvi == 5) result += "lăm";
                else if (donvi > 0) result += chuSo[donvi];
            }
            else if (chuc == 1)
            {
                result += "mười ";
                if (donvi == 5) result += "lăm";
                else if (donvi > 0) result += chuSo[donvi];
            }
            else if (chuc == 0 && donvi > 0)
            {
                if (tram > 0) result += "lẻ ";
                result += chuSo[donvi];
            }

            return result.Trim();
        }
    }
}
