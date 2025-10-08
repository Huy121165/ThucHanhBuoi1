using System;
using System.Windows.Forms;

namespace ThucHanhBuoi1
{
    public partial class DieuHuong : Form
    {
        public DieuHuong()
        {
            InitializeComponent();
        }

        private void btnBai01_Click(object sender, EventArgs e)
        {
            new Lab01_Bai01().Show();
        }

        private void btnBai02_Click(object sender, EventArgs e)
        {
            new Lab01_Bai02().Show();
        }

        private void btnBai03_Click(object sender, EventArgs e)
        {
            new Lab01_Bai03().Show();
        }

        private void btnBai04_Click(object sender, EventArgs e)
        {
            new Lab01_Bai04().Show();
        }

        private void btnBai05_Click(object sender, EventArgs e)
        {
            new Lab01_Bai05().Show();
        }

        private void btnBai31_Click(object sender, EventArgs e)
        {
            new Lab01_Bai31().Show();
        }

        private void btnBai06_Click(object sender, EventArgs e)
        {
            new Lab01_Bai06().Show();
        }

        private void btnBai07_Click(object sender, EventArgs e)
        {
            new Lab01_Bai07().Show();
        }

        private void btnBai08_Click(object sender, EventArgs e)
        {
            new Lab01_Bai08().Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
