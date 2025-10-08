namespace ThucHanhBuoi1
{
    partial class Lab01_Bai03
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
            lblTitle = new Label();
            lblSo = new Label();
            lblKetQua = new Label();
            txtSo = new TextBox();
            txtKetQua = new TextBox();
            btnDocSo = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            lblHuongDan = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Blue;
            lblTitle.Location = new Point(242, 30);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(113, 29);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐỌC SỐ";
            // 
            // lblSo
            // 
            lblSo.AutoSize = true;
            lblSo.Font = new Font("Microsoft Sans Serif", 10F);
            lblSo.Location = new Point(67, 138);
            lblSo.Margin = new Padding(4, 0, 4, 0);
            lblSo.Name = "lblSo";
            lblSo.Size = new Size(76, 20);
            lblSo.TabIndex = 2;
            lblSo.Text = "Nhập số:";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblKetQua.ForeColor = Color.Green;
            lblKetQua.Location = new Point(67, 200);
            lblKetQua.Margin = new Padding(4, 0, 4, 0);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(79, 20);
            lblKetQua.TabIndex = 3;
            lblKetQua.Text = "Kết quả:";
            // 
            // txtSo
            // 
            txtSo.Font = new Font("Microsoft Sans Serif", 10F);
            txtSo.Location = new Point(200, 134);
            txtSo.Margin = new Padding(4, 5, 4, 5);
            txtSo.Name = "txtSo";
            txtSo.Size = new Size(332, 26);
            txtSo.TabIndex = 4;
            // 
            // txtKetQua
            // 
            txtKetQua.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            txtKetQua.ForeColor = Color.Green;
            txtKetQua.Location = new Point(200, 195);
            txtKetQua.Margin = new Padding(4, 5, 4, 5);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(332, 30);
            txtKetQua.TabIndex = 5;
            txtKetQua.TextAlign = HorizontalAlignment.Center;
            // 
            // btnDocSo
            // 
            btnDocSo.Font = new Font("Microsoft Sans Serif", 10F);
            btnDocSo.Location = new Point(67, 277);
            btnDocSo.Margin = new Padding(4, 5, 4, 5);
            btnDocSo.Name = "btnDocSo";
            btnDocSo.Size = new Size(133, 54);
            btnDocSo.TabIndex = 6;
            btnDocSo.Text = "Đọc số";
            btnDocSo.UseVisualStyleBackColor = true;
            btnDocSo.Click += btnDocSo_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Microsoft Sans Serif", 10F);
            btnXoa.Location = new Point(233, 277);
            btnXoa.Margin = new Padding(4, 5, 4, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(133, 54);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Microsoft Sans Serif", 10F);
            btnThoat.Location = new Point(399, 277);
            btnThoat.Margin = new Padding(4, 5, 4, 5);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(133, 54);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblHuongDan
            // 
            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic);
            lblHuongDan.ForeColor = Color.Gray;
            lblHuongDan.Location = new Point(200, 84);
            lblHuongDan.Margin = new Padding(4, 0, 4, 0);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(193, 18);
            lblHuongDan.TabIndex = 1;
            lblHuongDan.Text = "(Nhập số nguyên từ 0 đến 9)";
            // 
            // Lab01_Bai03
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(600, 369);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnDocSo);
            Controls.Add(txtKetQua);
            Controls.Add(txtSo);
            Controls.Add(lblKetQua);
            Controls.Add(lblSo);
            Controls.Add(lblHuongDan);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Lab01_Bai03";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 03 - Đọc Số";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHuongDan;
        private System.Windows.Forms.Label lblSo;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.TextBox txtSo;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Button btnDocSo;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
    }
}