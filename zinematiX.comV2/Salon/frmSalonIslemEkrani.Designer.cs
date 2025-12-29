namespace zinematiX.comV2.Salon
{
    partial class frmSalonIslemEkrani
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
            this.Pnl_Top = new System.Windows.Forms.Panel();
            this.Lbl_Logo = new System.Windows.Forms.Label();
            this.Pb_Logo = new System.Windows.Forms.PictureBox();
            this.Btn_Close = new System.Windows.Forms.Button();
            this.Txt_Name = new System.Windows.Forms.TextBox();
            this.Lbl_Name = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Cb_Chair_Count = new System.Windows.Forms.ComboBox();
            this.Btn_Yonetmen_Kayit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.fLP_List = new System.Windows.Forms.FlowLayoutPanel();
            this.pnl_Result = new System.Windows.Forms.Panel();
            this.Lbl_Result = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Pnl_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Logo)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnl_Result.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Pnl_Top
            // 
            this.Pnl_Top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Pnl_Top.Controls.Add(this.Lbl_Logo);
            this.Pnl_Top.Controls.Add(this.Pb_Logo);
            this.Pnl_Top.Controls.Add(this.Btn_Close);
            this.Pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.Pnl_Top.ForeColor = System.Drawing.Color.White;
            this.Pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.Pnl_Top.Name = "Pnl_Top";
            this.Pnl_Top.Size = new System.Drawing.Size(377, 40);
            this.Pnl_Top.TabIndex = 18;
            // 
            // Lbl_Logo
            // 
            this.Lbl_Logo.AutoSize = true;
            this.Lbl_Logo.ForeColor = System.Drawing.Color.White;
            this.Lbl_Logo.Location = new System.Drawing.Point(37, 9);
            this.Lbl_Logo.Name = "Lbl_Logo";
            this.Lbl_Logo.Size = new System.Drawing.Size(171, 21);
            this.Lbl_Logo.TabIndex = 1;
            this.Lbl_Logo.Text = "SALON İŞLEM EKRANI";
            // 
            // Pb_Logo
            // 
            this.Pb_Logo.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pb_Logo.Image = global::zinematiX.comV2.Properties.Resources.Menu;
            this.Pb_Logo.Location = new System.Drawing.Point(0, 0);
            this.Pb_Logo.Name = "Pb_Logo";
            this.Pb_Logo.Size = new System.Drawing.Size(40, 40);
            this.Pb_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.Pb_Logo.TabIndex = 1;
            this.Pb_Logo.TabStop = false;
            // 
            // Btn_Close
            // 
            this.Btn_Close.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(241)))), ((int)(((byte)(244)))));
            this.Btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Close.Dock = System.Windows.Forms.DockStyle.Right;
            this.Btn_Close.FlatAppearance.BorderSize = 0;
            this.Btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Close.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Btn_Close.Location = new System.Drawing.Point(337, 0);
            this.Btn_Close.Name = "Btn_Close";
            this.Btn_Close.Size = new System.Drawing.Size(40, 40);
            this.Btn_Close.TabIndex = 1;
            this.Btn_Close.Text = "X";
            this.Btn_Close.UseVisualStyleBackColor = false;
            this.Btn_Close.Click += new System.EventHandler(this.Btn_Close_Click);
            this.Btn_Close.MouseLeave += new System.EventHandler(this.Btn_Close_MouseLeave);
            this.Btn_Close.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Btn_Close_MouseMove);
            // 
            // Txt_Name
            // 
            this.Txt_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(80)))), ((int)(((byte)(70)))));
            this.Txt_Name.Location = new System.Drawing.Point(17, 32);
            this.Txt_Name.Name = "Txt_Name";
            this.Txt_Name.Size = new System.Drawing.Size(224, 25);
            this.Txt_Name.TabIndex = 6;
            // 
            // Lbl_Name
            // 
            this.Lbl_Name.AutoSize = true;
            this.Lbl_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(80)))), ((int)(((byte)(70)))));
            this.Lbl_Name.Location = new System.Drawing.Point(13, 9);
            this.Lbl_Name.Name = "Lbl_Name";
            this.Lbl_Name.Size = new System.Drawing.Size(94, 19);
            this.Lbl_Name.TabIndex = 5;
            this.Lbl_Name.Text = "-SALON ADI-";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(80)))), ((int)(((byte)(70)))));
            this.label1.Location = new System.Drawing.Point(244, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 15);
            this.label1.TabIndex = 7;
            this.label1.Text = "-KOLTUK SAYISI-";
            // 
            // Cb_Chair_Count
            // 
            this.Cb_Chair_Count.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Cb_Chair_Count.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Chair_Count.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.Cb_Chair_Count.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.Cb_Chair_Count.ForeColor = System.Drawing.Color.White;
            this.Cb_Chair_Count.FormattingEnabled = true;
            this.Cb_Chair_Count.Location = new System.Drawing.Point(247, 32);
            this.Cb_Chair_Count.Name = "Cb_Chair_Count";
            this.Cb_Chair_Count.Size = new System.Drawing.Size(96, 25);
            this.Cb_Chair_Count.TabIndex = 8;
            // 
            // Btn_Yonetmen_Kayit
            // 
            this.Btn_Yonetmen_Kayit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Btn_Yonetmen_Kayit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Yonetmen_Kayit.FlatAppearance.BorderSize = 0;
            this.Btn_Yonetmen_Kayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Yonetmen_Kayit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Yonetmen_Kayit.ForeColor = System.Drawing.Color.White;
            this.Btn_Yonetmen_Kayit.Location = new System.Drawing.Point(17, 63);
            this.Btn_Yonetmen_Kayit.Name = "Btn_Yonetmen_Kayit";
            this.Btn_Yonetmen_Kayit.Size = new System.Drawing.Size(326, 34);
            this.Btn_Yonetmen_Kayit.TabIndex = 22;
            this.Btn_Yonetmen_Kayit.Text = "KAYIT TAMAMLA";
            this.Btn_Yonetmen_Kayit.UseVisualStyleBackColor = false;
            this.Btn_Yonetmen_Kayit.Click += new System.EventHandler(this.Btn_Yonetmen_Kayit_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.fLP_List);
            this.panel1.Controls.Add(this.pnl_Result);
            this.panel1.Location = new System.Drawing.Point(6, 157);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(359, 336);
            this.panel1.TabIndex = 20;
            // 
            // fLP_List
            // 
            this.fLP_List.AutoScroll = true;
            this.fLP_List.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(215)))), ((int)(((byte)(237)))));
            this.fLP_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fLP_List.Location = new System.Drawing.Point(0, 0);
            this.fLP_List.Margin = new System.Windows.Forms.Padding(0);
            this.fLP_List.Name = "fLP_List";
            this.fLP_List.Size = new System.Drawing.Size(359, 296);
            this.fLP_List.TabIndex = 3;
            // 
            // pnl_Result
            // 
            this.pnl_Result.Controls.Add(this.Lbl_Result);
            this.pnl_Result.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Result.Location = new System.Drawing.Point(0, 296);
            this.pnl_Result.Name = "pnl_Result";
            this.pnl_Result.Size = new System.Drawing.Size(359, 40);
            this.pnl_Result.TabIndex = 2;
            this.pnl_Result.Visible = false;
            // 
            // Lbl_Result
            // 
            this.Lbl_Result.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(252)))), ((int)(((byte)(245)))));
            this.Lbl_Result.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Lbl_Result.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(141)))), ((int)(((byte)(123)))));
            this.Lbl_Result.Location = new System.Drawing.Point(0, 0);
            this.Lbl_Result.Name = "Lbl_Result";
            this.Lbl_Result.Size = new System.Drawing.Size(359, 40);
            this.Lbl_Result.TabIndex = 1;
            this.Lbl_Result.Text = "KAYIT BULUNAMADI!";
            this.Lbl_Result.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.Btn_Yonetmen_Kayit);
            this.panel2.Controls.Add(this.Lbl_Name);
            this.panel2.Controls.Add(this.Cb_Chair_Count);
            this.panel2.Controls.Add(this.Txt_Name);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(6, 46);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(359, 105);
            this.panel2.TabIndex = 21;
            // 
            // frmSalonIslemEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(196)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(377, 505);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Pnl_Top);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmSalonIslemEkrani";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSalonKayitEkrani";
            this.Activated += new System.EventHandler(this.frmSalonIslemEkrani_Activated);
            this.Load += new System.EventHandler(this.frmSalonIslemEkrani_Load);
            this.Pnl_Top.ResumeLayout(false);
            this.Pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Logo)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnl_Result.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Pnl_Top;
        private System.Windows.Forms.Label Lbl_Logo;
        private System.Windows.Forms.PictureBox Pb_Logo;
        private System.Windows.Forms.Button Btn_Close;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Txt_Name;
        private System.Windows.Forms.Label Lbl_Name;
        private System.Windows.Forms.ComboBox Cb_Chair_Count;
        private System.Windows.Forms.Button Btn_Yonetmen_Kayit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_Result;
        private System.Windows.Forms.Label Lbl_Result;
        private System.Windows.Forms.FlowLayoutPanel fLP_List;
        private System.Windows.Forms.Panel panel2;
    }
}