namespace QuanLyDeCuong
{
    partial class frmAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel_Left = new System.Windows.Forms.Panel();
            this.btnQLND = new System.Windows.Forms.Button();
            this.btnQLDC = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnQLMH = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel_Body = new System.Windows.Forms.Panel();
            this.roundedPanel1 = new RoundedPanel();
            this.panel_Left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Left
            // 
            this.panel_Left.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel_Left.Controls.Add(this.btnQLND);
            this.panel_Left.Controls.Add(this.roundedPanel1);
            this.panel_Left.Controls.Add(this.btnQLDC);
            this.panel_Left.Controls.Add(this.btnDangXuat);
            this.panel_Left.Controls.Add(this.btnQLMH);
            this.panel_Left.Controls.Add(this.pictureBox1);
            this.panel_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_Left.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel_Left.Location = new System.Drawing.Point(0, 0);
            this.panel_Left.Name = "panel_Left";
            this.panel_Left.Size = new System.Drawing.Size(172, 593);
            this.panel_Left.TabIndex = 0;
            this.panel_Left.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_Left_Paint);
            // 
            // btnQLND
            // 
            this.btnQLND.BackgroundImage = global::QuanLyDeCuong.Properties.Resources.lovepik_button_png_image_401262761_wh860;
            this.btnQLND.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQLND.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLND.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnQLND.Location = new System.Drawing.Point(0, 271);
            this.btnQLND.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLND.Name = "btnQLND";
            this.btnQLND.Size = new System.Drawing.Size(172, 79);
            this.btnQLND.TabIndex = 1;
            this.btnQLND.Text = "Quản lý người dùng";
            this.btnQLND.UseVisualStyleBackColor = true;
            this.btnQLND.Click += new System.EventHandler(this.btnQLND_Click);
            // 
            // btnQLDC
            // 
            this.btnQLDC.BackgroundImage = global::QuanLyDeCuong.Properties.Resources.lovepik_button_png_image_401262761_wh860;
            this.btnQLDC.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQLDC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLDC.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnQLDC.Location = new System.Drawing.Point(0, 192);
            this.btnQLDC.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLDC.Name = "btnQLDC";
            this.btnQLDC.Size = new System.Drawing.Size(172, 79);
            this.btnQLDC.TabIndex = 4;
            this.btnQLDC.Text = "Quản lý đề cương";
            this.btnQLDC.UseVisualStyleBackColor = true;
            this.btnQLDC.Click += new System.EventHandler(this.btnQLDC_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackgroundImage = global::QuanLyDeCuong.Properties.Resources.lovepik_button_png_image_401262761_wh860;
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 534);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(172, 59);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnQLMH
            // 
            this.btnQLMH.BackgroundImage = global::QuanLyDeCuong.Properties.Resources.lovepik_button_png_image_401262761_wh860;
            this.btnQLMH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQLMH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLMH.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnQLMH.Location = new System.Drawing.Point(0, 113);
            this.btnQLMH.Margin = new System.Windows.Forms.Padding(0);
            this.btnQLMH.Name = "btnQLMH";
            this.btnQLMH.Size = new System.Drawing.Size(172, 79);
            this.btnQLMH.TabIndex = 0;
            this.btnQLMH.Text = "Quản lý môn học";
            this.btnQLMH.UseVisualStyleBackColor = true;
            this.btnQLMH.Click += new System.EventHandler(this.btnQLMH_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::QuanLyDeCuong.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(172, 113);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel_Body
            // 
            this.panel_Body.BackColor = System.Drawing.Color.Silver;
            this.panel_Body.BackgroundImage = global::QuanLyDeCuong.Properties.Resources.co_so_vat_chat_dai_hoc_giao_thong_van_tai_1;
            this.panel_Body.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Body.Location = new System.Drawing.Point(172, 0);
            this.panel_Body.Name = "panel_Body";
            this.panel_Body.Size = new System.Drawing.Size(1090, 593);
            this.panel_Body.TabIndex = 1;
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BorderRadius = 20;
            this.roundedPanel1.Location = new System.Drawing.Point(187, 2);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(1072, 590);
            this.roundedPanel1.TabIndex = 5;
            // 
            // frmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 593);
            this.Controls.Add(this.panel_Body);
            this.Controls.Add(this.panel_Left);
            this.Name = "frmAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAdmin_FormClosing);
            this.Load += new System.EventHandler(this.frmAdmin_Load);
            this.panel_Left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Left;
        private System.Windows.Forms.Panel panel_Body;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnQLND;
        private System.Windows.Forms.Button btnQLMH;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnQLDC;
        private RoundedPanel roundedPanel1;
    }
}