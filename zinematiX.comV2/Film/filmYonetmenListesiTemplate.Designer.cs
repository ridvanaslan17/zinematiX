namespace zinematiX.comV2.Film
{
    partial class filmYonetmenListesiTemplate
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Pb_Select = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Btn_Name = new System.Windows.Forms.Button();
            this.Lbl_ID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Select)).BeginInit();
            this.SuspendLayout();
            // 
            // Pb_Select
            // 
            this.Pb_Select.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Pb_Select.Cursor = System.Windows.Forms.Cursors.Default;
            this.Pb_Select.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pb_Select.Image = global::zinematiX.comV2.Properties.Resources.Selected;
            this.Pb_Select.Location = new System.Drawing.Point(0, 0);
            this.Pb_Select.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Pb_Select.Name = "Pb_Select";
            this.Pb_Select.Size = new System.Drawing.Size(27, 24);
            this.Pb_Select.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.Pb_Select.TabIndex = 9;
            this.Pb_Select.TabStop = false;
            this.Pb_Select.Click += new System.EventHandler(this.Pb_Select_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(27, 23);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(153, 1);
            this.panel1.TabIndex = 32;
            // 
            // Btn_Name
            // 
            this.Btn_Name.BackColor = System.Drawing.Color.White;
            this.Btn_Name.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Btn_Name.FlatAppearance.BorderSize = 0;
            this.Btn_Name.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Btn_Name.Location = new System.Drawing.Point(27, 0);
            this.Btn_Name.Name = "Btn_Name";
            this.Btn_Name.Size = new System.Drawing.Size(153, 23);
            this.Btn_Name.TabIndex = 33;
            this.Btn_Name.Text = "Btn_Name";
            this.Btn_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_Name.UseVisualStyleBackColor = false;
            this.Btn_Name.Click += new System.EventHandler(this.Btn_Name_Click);
            // 
            // Lbl_ID
            // 
            this.Lbl_ID.AutoSize = true;
            this.Lbl_ID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.Lbl_ID.Location = new System.Drawing.Point(113, 5);
            this.Lbl_ID.Name = "Lbl_ID";
            this.Lbl_ID.Size = new System.Drawing.Size(48, 19);
            this.Lbl_ID.TabIndex = 34;
            this.Lbl_ID.Text = "Lbl_ID";
            this.Lbl_ID.Visible = false;
            // 
            // filmYonetmenListesiTemplate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.Lbl_ID);
            this.Controls.Add(this.Btn_Name);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Pb_Select);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.Name = "filmYonetmenListesiTemplate";
            this.Size = new System.Drawing.Size(180, 24);
            this.Load += new System.EventHandler(this.filmYonetmenListesiTemplate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Select)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Pb_Select;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Button Btn_Name;
        public System.Windows.Forms.Label Lbl_ID;
    }
}
