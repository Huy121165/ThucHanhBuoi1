namespace ThucHanhBuoi1
{
    partial class Lab01_Bai08
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNhap = new System.Windows.Forms.Label();
            this.txtMon = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.lstMonAn = new System.Windows.Forms.ListBox();
            this.btnAnGi = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblNhap
            // 
            this.lblNhap.AutoSize = true;
            this.lblNhap.Location = new System.Drawing.Point(30, 25);
            this.lblNhap.Name = "lblNhap";
            this.lblNhap.Size = new System.Drawing.Size(147, 20);
            this.lblNhap.TabIndex = 0;
            this.lblNhap.Text = "Thêm món mới vào:";
            // 
            // txtMon
            // 
            this.txtMon.Location = new System.Drawing.Point(180, 22);
            this.txtMon.Name = "txtMon";
            this.txtMon.Size = new System.Drawing.Size(180, 27);
            this.txtMon.TabIndex = 1;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(370, 20);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(90, 30);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // lstMonAn
            // 
            this.lstMonAn.FormattingEnabled = true;
            this.lstMonAn.ItemHeight = 20;
            this.lstMonAn.Location = new System.Drawing.Point(30, 65);
            this.lstMonAn.Name = "lstMonAn";
            this.lstMonAn.Size = new System.Drawing.Size(430, 144);
            this.lstMonAn.TabIndex = 3;
            // 
            // btnAnGi
            // 
            this.btnAnGi.Location = new System.Drawing.Point(30, 225);
            this.btnAnGi.Name = "btnAnGi";
            this.btnAnGi.Size = new System.Drawing.Size(150, 35);
            this.btnAnGi.TabIndex = 4;
            this.btnAnGi.Text = "Hôm nay ăn gì?";
            this.btnAnGi.UseVisualStyleBackColor = true;
            this.btnAnGi.Click += new System.EventHandler(this.btnAnGi_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKetQua.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblKetQua.Location = new System.Drawing.Point(200, 230);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(177, 23);
            this.lblKetQua.TabIndex = 5;
            this.lblKetQua.Text = "👉 Hôm nay ăn: (trống)";
            // 
            // Lab01_Bai08
            // 
            this.ClientSize = new System.Drawing.Size(500, 280);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.btnAnGi);
            this.Controls.Add(this.lstMonAn);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txtMon);
            this.Controls.Add(this.lblNhap);
            this.Name = "Lab01_Bai08";
            this.Text = "Lab01 - Bài 8: Hôm nay ăn gì?";
            this.Load += new System.EventHandler(this.Lab01_Bai08_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblNhap;
        private TextBox txtMon;
        private Button btnThem;
        private ListBox lstMonAn;
        private Button btnAnGi;
        private Label lblKetQua;
    }
}
