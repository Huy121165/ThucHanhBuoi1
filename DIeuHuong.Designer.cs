namespace ThucHanhBuoi1
{
    partial class DieuHuong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnBai01 = new Button();
            btnBai02 = new Button();
            btnBai03 = new Button();
            btnBai04 = new Button();
            btnBai05 = new Button();
            btnBai31 = new Button();
            btnBai06 = new Button();
            btnBai07 = new Button();
            btnBai08 = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Blue;
            lblTitle.Location = new Point(132, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(479, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "LAB 01 - LẬP TRÌNH C# WINFORM";
            // 
            // btnBai01
            // 
            btnBai01.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai01.Location = new Point(90, 90);
            btnBai01.Name = "btnBai01";
            btnBai01.Size = new Size(260, 55);
            btnBai01.TabIndex = 1;
            btnBai01.Text = "Bài 01 - Tính Tổng";
            btnBai01.UseVisualStyleBackColor = true;
            btnBai01.Click += btnBai01_Click;
            // 
            // btnBai02
            // 
            btnBai02.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai02.Location = new Point(90, 155);
            btnBai02.Name = "btnBai02";
            btnBai02.Size = new Size(260, 55);
            btnBai02.TabIndex = 2;
            btnBai02.Text = "Bài 02 - Số lớn nhất / nhỏ nhất";
            btnBai02.UseVisualStyleBackColor = true;
            btnBai02.Click += btnBai02_Click;
            // 
            // btnBai03
            // 
            btnBai03.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai03.Location = new Point(90, 220);
            btnBai03.Name = "btnBai03";
            btnBai03.Size = new Size(260, 55);
            btnBai03.TabIndex = 3;
            btnBai03.Text = "Bài 03 - Đọc Số";
            btnBai03.UseVisualStyleBackColor = true;
            btnBai03.Click += btnBai03_Click;
            // 
            // btnBai04
            // 
            btnBai04.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai04.Location = new Point(380, 90);
            btnBai04.Name = "btnBai04";
            btnBai04.Size = new Size(260, 55);
            btnBai04.TabIndex = 4;
            btnBai04.Text = "Bài 04 - Quản lý phòng vé";
            btnBai04.UseVisualStyleBackColor = true;
            btnBai04.Click += btnBai04_Click;
            // 
            // btnBai05
            // 
            btnBai05.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai05.Location = new Point(380, 155);
            btnBai05.Name = "btnBai05";
            btnBai05.Size = new Size(260, 55);
            btnBai05.TabIndex = 5;
            btnBai05.Text = "Bài 05 - Bảng cửu chương";
            btnBai05.UseVisualStyleBackColor = true;
            btnBai05.Click += btnBai05_Click;
            // 
            // btnBai31
            // 
            btnBai31.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai31.Location = new Point(90, 285);
            btnBai31.Name = "btnBai31";
            btnBai31.Size = new Size(260, 55);
            btnBai31.TabIndex = 6;
            btnBai31.Text = "Bài 03.1 - Đọc số nâng cao";
            btnBai31.UseVisualStyleBackColor = true;
            btnBai31.Click += btnBai31_Click;
            // 
            // btnBai06
            // 
            btnBai06.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai06.Location = new Point(380, 220);
            btnBai06.Name = "btnBai06";
            btnBai06.Size = new Size(260, 55);
            btnBai06.TabIndex = 7;
            btnBai06.Text = "Bài 06 - Cung hoàng đạo";
            btnBai06.UseVisualStyleBackColor = true;
            btnBai06.Click += btnBai06_Click;
            // 
            // btnBai07
            // 
            btnBai07.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai07.Location = new Point(380, 285);
            btnBai07.Name = "btnBai07";
            btnBai07.Size = new Size(260, 55);
            btnBai07.TabIndex = 8;
            btnBai07.Text = "Bài 07 - Xử lý mảng điểm";
            btnBai07.UseVisualStyleBackColor = true;
            btnBai07.Click += btnBai07_Click;
            // 
            // btnBai08
            // 
            btnBai08.Font = new Font("Microsoft Sans Serif", 10F);
            btnBai08.Location = new Point(235, 346);
            btnBai08.Name = "btnBai08";
            btnBai08.Size = new Size(260, 55);
            btnBai08.TabIndex = 9;
            btnBai08.Text = "Bài 08 - Hôm nay ăn gì";
            btnBai08.UseVisualStyleBackColor = true;
            btnBai08.Click += btnBai08_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Microsoft Sans Serif", 10F);
            btnExit.Location = new Point(260, 430);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(200, 55);
            btnExit.TabIndex = 10;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // DieuHuong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(720, 520);
            Controls.Add(btnExit);
            Controls.Add(btnBai08);
            Controls.Add(btnBai07);
            Controls.Add(btnBai06);
            Controls.Add(btnBai31);
            Controls.Add(btnBai05);
            Controls.Add(btnBai04);
            Controls.Add(btnBai03);
            Controls.Add(btnBai02);
            Controls.Add(btnBai01);
            Controls.Add(lblTitle);
            Name = "DieuHuong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab 01 - Menu Điều Hướng";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Button btnBai01, btnBai02, btnBai03, btnBai04, btnBai05;
        private Button btnBai31, btnBai06, btnBai07, btnBai08, btnExit;
    }
}
