namespace ThucHanhBuoi1
{
    partial class Lab01_Bai07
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
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnXuLy = new System.Windows.Forms.Button();
            this.lstKetQua = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblNhap
            // 
            this.lblNhap.AutoSize = true;
            this.lblNhap.Location = new System.Drawing.Point(35, 35);
            this.lblNhap.Name = "lblNhap";
            this.lblNhap.Size = new System.Drawing.Size(228, 20);
            this.lblNhap.TabIndex = 0;
            this.lblNhap.Text = "Nhập (Tên, điểm1, điểm2, ...):";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(35, 60);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(300, 27);
            this.txtInput.TabIndex = 1;
            // 
            // btnXuLy
            // 
            this.btnXuLy.Location = new System.Drawing.Point(355, 60);
            this.btnXuLy.Name = "btnXuLy";
            this.btnXuLy.Size = new System.Drawing.Size(100, 30);
            this.btnXuLy.TabIndex = 2;
            this.btnXuLy.Text = "Xử lý";
            this.btnXuLy.UseVisualStyleBackColor = true;
            this.btnXuLy.Click += new System.EventHandler(this.btnXuLy_Click);
            // 
            // lstKetQua
            // 
            this.lstKetQua.FormattingEnabled = true;
            this.lstKetQua.ItemHeight = 20;
            this.lstKetQua.Location = new System.Drawing.Point(35, 110);
            this.lstKetQua.Name = "lstKetQua";
            this.lstKetQua.Size = new System.Drawing.Size(420, 144);
            this.lstKetQua.TabIndex = 3;
            // 
            // Lab01_Bai07
            // 
            this.ClientSize = new System.Drawing.Size(500, 280);
            this.Controls.Add(this.lstKetQua);
            this.Controls.Add(this.btnXuLy);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblNhap);
            this.Name = "Lab01_Bai07";
            this.Text = "Lab01 - Bài 7: Xử lý mảng điểm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblNhap;
        private TextBox txtInput;
        private Button btnXuLy;
        private ListBox lstKetQua;
    }
}
