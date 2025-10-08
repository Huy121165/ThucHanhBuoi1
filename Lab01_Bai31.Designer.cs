namespace ThucHanhBuoi1
{
    partial class Lab01_Bai31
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
            this.txtSo = new System.Windows.Forms.TextBox();
            this.btnDoc = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.txtChu = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblNhap
            // 
            this.lblNhap.AutoSize = true;
            this.lblNhap.Location = new System.Drawing.Point(35, 35);
            this.lblNhap.Name = "lblNhap";
            this.lblNhap.Size = new System.Drawing.Size(83, 20);
            this.lblNhap.TabIndex = 0;
            this.lblNhap.Text = "Nhập số:";
            // 
            // txtSo
            // 
            this.txtSo.Location = new System.Drawing.Point(130, 32);
            this.txtSo.Name = "txtSo";
            this.txtSo.Size = new System.Drawing.Size(200, 27);
            this.txtSo.TabIndex = 1;
            // 
            // btnDoc
            // 
            this.btnDoc.Location = new System.Drawing.Point(130, 75);
            this.btnDoc.Name = "btnDoc";
            this.btnDoc.Size = new System.Drawing.Size(120, 35);
            this.btnDoc.TabIndex = 2;
            this.btnDoc.Text = "Đọc số";
            this.btnDoc.UseVisualStyleBackColor = true;
            this.btnDoc.Click += new System.EventHandler(this.btnDoc_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(35, 130);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(83, 20);
            this.lblKetQua.TabIndex = 3;
            this.lblKetQua.Text = "Cách đọc:";
            // 
            // txtChu
            // 
            this.txtChu.Location = new System.Drawing.Point(130, 127);
            this.txtChu.Multiline = true;
            this.txtChu.Name = "txtChu";
            this.txtChu.ReadOnly = true;
            this.txtChu.Size = new System.Drawing.Size(300, 80);
            this.txtChu.TabIndex = 4;
            // 
            // Lab01_Bai31
            // 
            this.ClientSize = new System.Drawing.Size(470, 240);
            this.Controls.Add(this.txtChu);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.btnDoc);
            this.Controls.Add(this.txtSo);
            this.Controls.Add(this.lblNhap);
            this.Name = "Lab01_Bai31";
            this.Text = "Lab01 - Bài 3.1: Đọc số nâng cao";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblNhap;
        private TextBox txtSo;
        private Button btnDoc;
        private Label lblKetQua;
        private TextBox txtChu;
    }
}
