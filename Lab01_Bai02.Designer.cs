namespace ThucHanhBuoi1
{
    partial class Lab01_Bai02
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lbl1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            txtSoThuNhat = new TextBox();
            txtSoThuHai = new TextBox();
            txtSoThuBa = new TextBox();
            btnTim = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            lbl4 = new Label();
            lbl5 = new Label();
            txtSoLonNhat = new TextBox();
            txtSoNhoNhat = new TextBox();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(40, 30);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(91, 20);
            lbl1.TabIndex = 0;
            lbl1.Text = "Số Thứ Nhất";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(260, 27);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(82, 20);
            lbl2.TabIndex = 1;
            lbl2.Text = "Số Thứ Hai";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(460, 30);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(76, 20);
            lbl3.TabIndex = 2;
            lbl3.Text = "Số Thứ Ba";
            // 
            // txtSoThuNhat
            // 
            txtSoThuNhat.Location = new Point(40, 50);
            txtSoThuNhat.Name = "txtSoThuNhat";
            txtSoThuNhat.Size = new Size(100, 27);
            txtSoThuNhat.TabIndex = 3;
            // 
            // txtSoThuHai
            // 
            txtSoThuHai.Location = new Point(260, 50);
            txtSoThuHai.Name = "txtSoThuHai";
            txtSoThuHai.Size = new Size(100, 27);
            txtSoThuHai.TabIndex = 4;
            txtSoThuHai.TextChanged += txtSoThuHai_TextChanged;
            // 
            // txtSoThuBa
            // 
            txtSoThuBa.Location = new Point(460, 50);
            txtSoThuBa.Name = "txtSoThuBa";
            txtSoThuBa.Size = new Size(100, 27);
            txtSoThuBa.TabIndex = 5;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(260, 103);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(100, 34);
            btnTim.TabIndex = 6;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(260, 143);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 34);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(262, 180);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(98, 34);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(40, 164);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(90, 20);
            lbl4.TabIndex = 9;
            lbl4.Text = "Số Lớn Nhất";
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.Location = new Point(460, 164);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(94, 20);
            lbl5.TabIndex = 10;
            lbl5.Text = "Số Nhỏ Nhất";
            // 
            // txtSoLonNhat
            // 
            txtSoLonNhat.Location = new Point(40, 187);
            txtSoLonNhat.Name = "txtSoLonNhat";
            txtSoLonNhat.ReadOnly = true;
            txtSoLonNhat.Size = new Size(100, 27);
            txtSoLonNhat.TabIndex = 11;
            // 
            // txtSoNhoNhat
            // 
            txtSoNhoNhat.Location = new Point(460, 187);
            txtSoNhoNhat.Name = "txtSoNhoNhat";
            txtSoNhoNhat.ReadOnly = true;
            txtSoNhoNhat.Size = new Size(100, 27);
            txtSoNhoNhat.TabIndex = 12;
            txtSoNhoNhat.TextChanged += txtSoNhoNhat_TextChanged;
            // 
            // Lab01_Bai02
            // 
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(600, 250);
            Controls.Add(txtSoNhoNhat);
            Controls.Add(txtSoLonNhat);
            Controls.Add(lbl5);
            Controls.Add(lbl4);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnTim);
            Controls.Add(txtSoThuBa);
            Controls.Add(txtSoThuHai);
            Controls.Add(txtSoThuNhat);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Name = "Lab01_Bai02";
            Text = "BaiTH1";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.TextBox txtSoThuNhat;
        private System.Windows.Forms.TextBox txtSoThuHai;
        private System.Windows.Forms.TextBox txtSoThuBa;
        private System.Windows.Forms.TextBox txtSoLonNhat;
        private System.Windows.Forms.TextBox txtSoNhoNhat;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
    }
}
