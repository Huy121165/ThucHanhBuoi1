namespace ThucHanhBuoi1
{
    partial class Lab01_Bai06
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numNgay = new System.Windows.Forms.NumericUpDown();
            this.numThang = new System.Windows.Forms.NumericUpDown();
            this.btnXem = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tháng:";
            // 
            // numNgay
            // 
            this.numNgay.Location = new System.Drawing.Point(110, 33);
            this.numNgay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            this.numNgay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNgay.Name = "numNgay";
            this.numNgay.Size = new System.Drawing.Size(100, 27);
            this.numNgay.TabIndex = 2;
            this.numNgay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numThang
            // 
            this.numThang.Location = new System.Drawing.Point(110, 78);
            this.numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numThang.Name = "numThang";
            this.numThang.Size = new System.Drawing.Size(100, 27);
            this.numThang.TabIndex = 3;
            this.numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(250, 53);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(120, 35);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem cung";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKetQua.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblKetQua.Location = new System.Drawing.Point(35, 135);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(198, 23);
            this.lblKetQua.TabIndex = 5;
            this.lblKetQua.Text = "Cung hoàng đạo: (trống)";
            // 
            // Lab01_Bai06
            // 
            this.ClientSize = new System.Drawing.Size(420, 200);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.numThang);
            this.Controls.Add(this.numNgay);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Lab01_Bai06";
            this.Text = "Lab01 - Bài 6: Cung hoàng đạo";
            ((System.ComponentModel.ISupportInitialize)(this.numNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label label1;
        private Label label2;
        private NumericUpDown numNgay;
        private NumericUpDown numThang;
        private Button btnXem;
        private Label lblKetQua;
    }
}
