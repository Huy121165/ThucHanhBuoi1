namespace ThucHanhBuoi1
{ 
    partial class Lab01_Bai04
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtTenKH = new TextBox();
            label2 = new Label();
            comboBoxPhim = new ComboBox();
            label3 = new Label();
            comboBoxPhong = new ComboBox();
            label4 = new Label();
            checkedListBoxGhe = new CheckedListBox();
            btnDatVe = new Button();
            listBoxKetQua = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 28);
            label1.Name = "label1";
            label1.Size = new Size(118, 20);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên khách:";
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(155, 25);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(250, 27);
            txtTenKH.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 70);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 2;
            label2.Text = "Chọn phim:";
            // 
            // comboBoxPhim
            // 
            comboBoxPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPhim.FormattingEnabled = true;
            comboBoxPhim.Location = new Point(155, 67);
            comboBoxPhim.Name = "comboBoxPhim";
            comboBoxPhim.Size = new Size(250, 28);
            comboBoxPhim.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 114);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 4;
            label3.Text = "Phòng chiếu:";
            // 
            // comboBoxPhong
            // 
            comboBoxPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPhong.FormattingEnabled = true;
            comboBoxPhong.Location = new Point(155, 111);
            comboBoxPhong.Name = "comboBoxPhong";
            comboBoxPhong.Size = new Size(250, 28);
            comboBoxPhong.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 158);
            label4.Name = "label4";
            label4.Size = new Size(109, 20);
            label4.TabIndex = 6;
            label4.Text = "Chọn ghế ngồi:";
            // 
            // checkedListBoxGhe
            // 
            checkedListBoxGhe.FormattingEnabled = true;
            checkedListBoxGhe.Location = new Point(28, 181);
            checkedListBoxGhe.MultiColumn = true;
            checkedListBoxGhe.Name = "checkedListBoxGhe";
            checkedListBoxGhe.Size = new Size(377, 136);
            checkedListBoxGhe.TabIndex = 7;
            checkedListBoxGhe.SelectedIndexChanged += checkedListBoxGhe_SelectedIndexChanged;
            // 
            // btnDatVe
            // 
            btnDatVe.Location = new Point(28, 330);
            btnDatVe.Name = "btnDatVe";
            btnDatVe.Size = new Size(377, 35);
            btnDatVe.TabIndex = 8;
            btnDatVe.Text = "Đặt vé";
            btnDatVe.UseVisualStyleBackColor = true;
            btnDatVe.Click += btnDatVe_Click;
            // 
            // listBoxKetQua
            // 
            listBoxKetQua.FormattingEnabled = true;
            listBoxKetQua.HorizontalScrollbar = true;
            listBoxKetQua.Location = new Point(28, 382);
            listBoxKetQua.Name = "listBoxKetQua";
            listBoxKetQua.Size = new Size(377, 144);
            listBoxKetQua.TabIndex = 9;
            listBoxKetQua.SelectedIndexChanged += listBoxKetQua_SelectedIndexChanged;
            // 
            // Lab01_Bai04
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 550);
            Controls.Add(listBoxKetQua);
            Controls.Add(btnDatVe);
            Controls.Add(checkedListBoxGhe);
            Controls.Add(label4);
            Controls.Add(comboBoxPhong);
            Controls.Add(label3);
            Controls.Add(comboBoxPhim);
            Controls.Add(label2);
            Controls.Add(txtTenKH);
            Controls.Add(label1);
            Name = "Lab01_Bai04";
            Text = "Quản lý phòng vé";
            Load += Lab01_Bai04_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTenKH;
        private Label label2;
        private ComboBox comboBoxPhim;
        private Label label3;
        private ComboBox comboBoxPhong;
        private Label label4;
        private CheckedListBox checkedListBoxGhe;
        private Button btnDatVe;
        private ListBox listBoxKetQua;
    }
}
