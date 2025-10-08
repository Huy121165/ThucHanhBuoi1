namespace ThucHanhBuoi1
{
    partial class Lab01_Bai05
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.btnTinh = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblTong = new System.Windows.Forms.Label();
            this.lblHieu = new System.Windows.Forms.Label();
            this.lblTich = new System.Windows.Forms.Label();
            this.lblThuong = new System.Windows.Forms.Label();
            this.lblLuyThua = new System.Windows.Forms.Label();
            this.txtTong = new System.Windows.Forms.TextBox();
            this.txtHieu = new System.Windows.Forms.TextBox();
            this.txtTich = new System.Windows.Forms.TextBox();
            this.txtThuong = new System.Windows.Forms.TextBox();
            this.txtLuyThua = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(40, 35);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(28, 20);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "A:";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(40, 75);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(27, 20);
            this.lblB.TabIndex = 1;
            this.lblB.Text = "B:";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(80, 32);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(150, 27);
            this.txtA.TabIndex = 2;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(80, 72);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(150, 27);
            this.txtB.TabIndex = 3;
            // 
            // btnTinh
            // 
            this.btnTinh.Location = new System.Drawing.Point(270, 30);
            this.btnTinh.Name = "btnTinh";
            this.btnTinh.Size = new System.Drawing.Size(100, 30);
            this.btnTinh.TabIndex = 4;
            this.btnTinh.Text = "Tính";
            this.btnTinh.UseVisualStyleBackColor = true;
            this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(270, 70);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 30);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(270, 110);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 30);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblTong
            // 
            this.lblTong.AutoSize = true;
            this.lblTong.Location = new System.Drawing.Point(40, 130);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(50, 20);
            this.lblTong.TabIndex = 7;
            this.lblTong.Text = "Tổng:";
            // 
            // lblHieu
            // 
            this.lblHieu.AutoSize = true;
            this.lblHieu.Location = new System.Drawing.Point(40, 165);
            this.lblHieu.Name = "lblHieu";
            this.lblHieu.Size = new System.Drawing.Size(43, 20);
            this.lblHieu.TabIndex = 8;
            this.lblHieu.Text = "Hiệu:";
            // 
            // lblTich
            // 
            this.lblTich.AutoSize = true;
            this.lblTich.Location = new System.Drawing.Point(40, 200);
            this.lblTich.Name = "lblTich";
            this.lblTich.Size = new System.Drawing.Size(40, 20);
            this.lblTich.TabIndex = 9;
            this.lblTich.Text = "Tích:";
            // 
            // lblThuong
            // 
            this.lblThuong.AutoSize = true;
            this.lblThuong.Location = new System.Drawing.Point(40, 235);
            this.lblThuong.Name = "lblThuong";
            this.lblThuong.Size = new System.Drawing.Size(64, 20);
            this.lblThuong.TabIndex = 10;
            this.lblThuong.Text = "Thương:";
            // 
            // lblLuyThua
            // 
            this.lblLuyThua.AutoSize = true;
            this.lblLuyThua.Location = new System.Drawing.Point(40, 270);
            this.lblLuyThua.Name = "lblLuyThua";
            this.lblLuyThua.Size = new System.Drawing.Size(74, 20);
            this.lblLuyThua.TabIndex = 11;
            this.lblLuyThua.Text = "Lũy thừa:";
            // 
            // txtTong
            // 
            this.txtTong.Location = new System.Drawing.Point(130, 127);
            this.txtTong.Name = "txtTong";
            this.txtTong.ReadOnly = true;
            this.txtTong.Size = new System.Drawing.Size(120, 27);
            this.txtTong.TabIndex = 12;
            // 
            // txtHieu
            // 
            this.txtHieu.Location = new System.Drawing.Point(130, 162);
            this.txtHieu.Name = "txtHieu";
            this.txtHieu.ReadOnly = true;
            this.txtHieu.Size = new System.Drawing.Size(120, 27);
            this.txtHieu.TabIndex = 13;
            // 
            // txtTich
            // 
            this.txtTich.Location = new System.Drawing.Point(130, 197);
            this.txtTich.Name = "txtTich";
            this.txtTich.ReadOnly = true;
            this.txtTich.Size = new System.Drawing.Size(120, 27);
            this.txtTich.TabIndex = 14;
            // 
            // txtThuong
            // 
            this.txtThuong.Location = new System.Drawing.Point(130, 232);
            this.txtThuong.Name = "txtThuong";
            this.txtThuong.ReadOnly = true;
            this.txtThuong.Size = new System.Drawing.Size(120, 27);
            this.txtThuong.TabIndex = 15;
            // 
            // txtLuyThua
            // 
            this.txtLuyThua.Location = new System.Drawing.Point(130, 267);
            this.txtLuyThua.Name = "txtLuyThua";
            this.txtLuyThua.ReadOnly = true;
            this.txtLuyThua.Size = new System.Drawing.Size(120, 27);
            this.txtLuyThua.TabIndex = 16;
            // 
            // Lab01_Bai05
            // 
            this.ClientSize = new System.Drawing.Size(420, 330);
            this.Controls.Add(this.txtLuyThua);
            this.Controls.Add(this.txtThuong);
            this.Controls.Add(this.txtTich);
            this.Controls.Add(this.txtHieu);
            this.Controls.Add(this.txtTong);
            this.Controls.Add(this.lblLuyThua);
            this.Controls.Add(this.lblThuong);
            this.Controls.Add(this.lblTich);
            this.Controls.Add(this.lblHieu);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnTinh);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.lblA);
            this.Name = "Lab01_Bai05";
            this.Text = "Lab01 - Bài 5: Tính toán A, B";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblA;
        private Label lblB;
        private TextBox txtA;
        private TextBox txtB;
        private Button btnTinh;
        private Button btnXoa;
        private Button btnThoat;
        private Label lblTong;
        private Label lblHieu;
        private Label lblTich;
        private Label lblThuong;
        private Label lblLuyThua;
        private TextBox txtTong;
        private TextBox txtHieu;
        private TextBox txtTich;
        private TextBox txtThuong;
        private TextBox txtLuyThua;
    }
}
