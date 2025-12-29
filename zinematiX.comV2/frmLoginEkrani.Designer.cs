namespace zinematiX.comV2
{
    partial class frmLoginEkrani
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
            this.Lbl_Company = new System.Windows.Forms.Label();
            this.Lbl_Version = new System.Windows.Forms.Label();
            this.Btn_Login = new System.Windows.Forms.Button();
            this.Lbl_Security_Code = new System.Windows.Forms.Label();
            this.Txt_Security_Code = new System.Windows.Forms.TextBox();
            this.Lbl_Code = new System.Windows.Forms.Label();
            this.Lbl_Password = new System.Windows.Forms.Label();
            this.Txt_User = new System.Windows.Forms.TextBox();
            this.Lbl_UserName = new System.Windows.Forms.Label();
            this.Lbl_Logo = new System.Windows.Forms.Label();
            this.Btn_Exit = new System.Windows.Forms.Button();
            this.Txt_Password = new System.Windows.Forms.TextBox();
            this.Pnl_Top = new System.Windows.Forms.Panel();
            this.Pb_Change_Code = new System.Windows.Forms.PictureBox();
            this.Pb_LoginForm = new System.Windows.Forms.PictureBox();
            this.Pb_Password = new System.Windows.Forms.PictureBox();
            this.Pb_Logo = new System.Windows.Forms.PictureBox();
            this.Pnl_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Change_Code)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_LoginForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Password)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // Lbl_Company
            // 
            this.Lbl_Company.AutoSize = true;
            this.Lbl_Company.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Company.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Lbl_Company.Location = new System.Drawing.Point(300, 206);
            this.Lbl_Company.Name = "Lbl_Company";
            this.Lbl_Company.Size = new System.Drawing.Size(126, 13);
            this.Lbl_Company.TabIndex = 27;
            this.Lbl_Company.Text = "@codingwithMuharrem";
            // 
            // Lbl_Version
            // 
            this.Lbl_Version.AutoSize = true;
            this.Lbl_Version.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Version.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(129)))), ((int)(((byte)(144)))));
            this.Lbl_Version.Location = new System.Drawing.Point(8, 206);
            this.Lbl_Version.Name = "Lbl_Version";
            this.Lbl_Version.Size = new System.Drawing.Size(78, 13);
            this.Lbl_Version.TabIndex = 26;
            this.Lbl_Version.Text = "Version:2.0.0.1";
            // 
            // Btn_Login
            // 
            this.Btn_Login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(175)))), ((int)(((byte)(90)))));
            this.Btn_Login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Login.FlatAppearance.BorderSize = 0;
            this.Btn_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Login.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Login.ForeColor = System.Drawing.Color.White;
            this.Btn_Login.Location = new System.Drawing.Point(233, 152);
            this.Btn_Login.Name = "Btn_Login";
            this.Btn_Login.Size = new System.Drawing.Size(180, 43);
            this.Btn_Login.TabIndex = 23;
            this.Btn_Login.Text = "GİRİŞ YAP";
            this.Btn_Login.UseVisualStyleBackColor = false;
            this.Btn_Login.Click += new System.EventHandler(this.Btn_Login_Click);
            this.Btn_Login.MouseLeave += new System.EventHandler(this.Btn_Login_MouseLeave);
            this.Btn_Login.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Btn_Login_MouseMove);
            // 
            // Lbl_Security_Code
            // 
            this.Lbl_Security_Code.AutoSize = true;
            this.Lbl_Security_Code.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Security_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(129)))), ((int)(((byte)(144)))));
            this.Lbl_Security_Code.Location = new System.Drawing.Point(327, 124);
            this.Lbl_Security_Code.Name = "Lbl_Security_Code";
            this.Lbl_Security_Code.Size = new System.Drawing.Size(41, 19);
            this.Lbl_Security_Code.TabIndex = 22;
            this.Lbl_Security_Code.Text = "Code";
            // 
            // Txt_Security_Code
            // 
            this.Txt_Security_Code.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Security_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(80)))), ((int)(((byte)(70)))));
            this.Txt_Security_Code.Location = new System.Drawing.Point(233, 121);
            this.Txt_Security_Code.Name = "Txt_Security_Code";
            this.Txt_Security_Code.Size = new System.Drawing.Size(90, 25);
            this.Txt_Security_Code.TabIndex = 21;
            // 
            // Lbl_Code
            // 
            this.Lbl_Code.AutoSize = true;
            this.Lbl_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Lbl_Code.Location = new System.Drawing.Point(124, 123);
            this.Lbl_Code.Name = "Lbl_Code";
            this.Lbl_Code.Size = new System.Drawing.Size(106, 21);
            this.Lbl_Code.TabIndex = 20;
            this.Lbl_Code.Text = "Güvelik Kodu";
            // 
            // Lbl_Password
            // 
            this.Lbl_Password.AutoSize = true;
            this.Lbl_Password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Lbl_Password.Location = new System.Drawing.Point(185, 92);
            this.Lbl_Password.Name = "Lbl_Password";
            this.Lbl_Password.Size = new System.Drawing.Size(44, 21);
            this.Lbl_Password.TabIndex = 18;
            this.Lbl_Password.Text = "Şifre";
            // 
            // Txt_User
            // 
            this.Txt_User.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_User.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(80)))), ((int)(((byte)(70)))));
            this.Txt_User.Location = new System.Drawing.Point(233, 59);
            this.Txt_User.Name = "Txt_User";
            this.Txt_User.Size = new System.Drawing.Size(180, 25);
            this.Txt_User.TabIndex = 17;
            this.Txt_User.Text = "Muharrem";
            // 
            // Lbl_UserName
            // 
            this.Lbl_UserName.AutoSize = true;
            this.Lbl_UserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Lbl_UserName.Location = new System.Drawing.Point(131, 61);
            this.Lbl_UserName.Name = "Lbl_UserName";
            this.Lbl_UserName.Size = new System.Drawing.Size(99, 21);
            this.Lbl_UserName.TabIndex = 16;
            this.Lbl_UserName.Text = "Kullanıcı Adı";
            // 
            // Lbl_Logo
            // 
            this.Lbl_Logo.AutoSize = true;
            this.Lbl_Logo.ForeColor = System.Drawing.Color.White;
            this.Lbl_Logo.Location = new System.Drawing.Point(37, 9);
            this.Lbl_Logo.Name = "Lbl_Logo";
            this.Lbl_Logo.Size = new System.Drawing.Size(117, 21);
            this.Lbl_Logo.TabIndex = 1;
            this.Lbl_Logo.Text = "zinematiX.com";
            // 
            // Btn_Exit
            // 
            this.Btn_Exit.BackColor = System.Drawing.Color.White;
            this.Btn_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.Btn_Exit.FlatAppearance.BorderSize = 0;
            this.Btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Exit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Btn_Exit.Location = new System.Drawing.Point(390, 0);
            this.Btn_Exit.Name = "Btn_Exit";
            this.Btn_Exit.Size = new System.Drawing.Size(40, 40);
            this.Btn_Exit.TabIndex = 1;
            this.Btn_Exit.Text = "X";
            this.Btn_Exit.UseVisualStyleBackColor = false;
            this.Btn_Exit.Click += new System.EventHandler(this.Btn_Exit_Click);
            this.Btn_Exit.MouseLeave += new System.EventHandler(this.Btn_Exit_MouseLeave);
            this.Btn_Exit.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Btn_Exit_MouseMove);
            // 
            // Txt_Password
            // 
            this.Txt_Password.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(80)))), ((int)(((byte)(70)))));
            this.Txt_Password.Location = new System.Drawing.Point(233, 90);
            this.Txt_Password.Name = "Txt_Password";
            this.Txt_Password.Size = new System.Drawing.Size(180, 25);
            this.Txt_Password.TabIndex = 19;
            this.Txt_Password.Text = "123";
            this.Txt_Password.UseSystemPasswordChar = true;
            // 
            // Pnl_Top
            // 
            this.Pnl_Top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.Pnl_Top.Controls.Add(this.Lbl_Logo);
            this.Pnl_Top.Controls.Add(this.Pb_Logo);
            this.Pnl_Top.Controls.Add(this.Btn_Exit);
            this.Pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.Pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.Pnl_Top.Name = "Pnl_Top";
            this.Pnl_Top.Size = new System.Drawing.Size(430, 40);
            this.Pnl_Top.TabIndex = 15;
            // 
            // Pb_Change_Code
            // 
            this.Pb_Change_Code.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Pb_Change_Code.Image = global::zinematiX.comV2.Properties.Resources.Change;
            this.Pb_Change_Code.Location = new System.Drawing.Point(302, 124);
            this.Pb_Change_Code.Name = "Pb_Change_Code";
            this.Pb_Change_Code.Size = new System.Drawing.Size(20, 20);
            this.Pb_Change_Code.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.Pb_Change_Code.TabIndex = 28;
            this.Pb_Change_Code.TabStop = false;
            this.Pb_Change_Code.Click += new System.EventHandler(this.Pb_Change_Code_Click);
            // 
            // Pb_LoginForm
            // 
            this.Pb_LoginForm.Image = global::zinematiX.comV2.Properties.Resources.Login;
            this.Pb_LoginForm.Location = new System.Drawing.Point(12, 61);
            this.Pb_LoginForm.Name = "Pb_LoginForm";
            this.Pb_LoginForm.Size = new System.Drawing.Size(100, 100);
            this.Pb_LoginForm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.Pb_LoginForm.TabIndex = 25;
            this.Pb_LoginForm.TabStop = false;
            // 
            // Pb_Password
            // 
            this.Pb_Password.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Pb_Password.Image = global::zinematiX.comV2.Properties.Resources.Hide;
            this.Pb_Password.Location = new System.Drawing.Point(391, 92);
            this.Pb_Password.Name = "Pb_Password";
            this.Pb_Password.Size = new System.Drawing.Size(20, 20);
            this.Pb_Password.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pb_Password.TabIndex = 24;
            this.Pb_Password.TabStop = false;
            this.Pb_Password.Click += new System.EventHandler(this.Pb_Password_Click);
            // 
            // Pb_Logo
            // 
            this.Pb_Logo.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pb_Logo.Image = global::zinematiX.comV2.Properties.Resources.Logo;
            this.Pb_Logo.Location = new System.Drawing.Point(0, 0);
            this.Pb_Logo.Name = "Pb_Logo";
            this.Pb_Logo.Size = new System.Drawing.Size(40, 40);
            this.Pb_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.Pb_Logo.TabIndex = 1;
            this.Pb_Logo.TabStop = false;
            // 
            // frmLoginEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(430, 223);
            this.Controls.Add(this.Pb_Change_Code);
            this.Controls.Add(this.Lbl_Company);
            this.Controls.Add(this.Lbl_Version);
            this.Controls.Add(this.Pb_LoginForm);
            this.Controls.Add(this.Pb_Password);
            this.Controls.Add(this.Btn_Login);
            this.Controls.Add(this.Lbl_Security_Code);
            this.Controls.Add(this.Txt_Security_Code);
            this.Controls.Add(this.Lbl_Code);
            this.Controls.Add(this.Lbl_Password);
            this.Controls.Add(this.Txt_User);
            this.Controls.Add(this.Lbl_UserName);
            this.Controls.Add(this.Txt_Password);
            this.Controls.Add(this.Pnl_Top);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmLoginEkrani";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmLoginEkrani_Load);
            this.Pnl_Top.ResumeLayout(false);
            this.Pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Change_Code)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_LoginForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Password)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Pb_Change_Code;
        private System.Windows.Forms.Label Lbl_Company;
        private System.Windows.Forms.Label Lbl_Version;
        private System.Windows.Forms.PictureBox Pb_LoginForm;
        private System.Windows.Forms.PictureBox Pb_Password;
        private System.Windows.Forms.Button Btn_Login;
        private System.Windows.Forms.Label Lbl_Security_Code;
        private System.Windows.Forms.TextBox Txt_Security_Code;
        private System.Windows.Forms.Label Lbl_Code;
        private System.Windows.Forms.Label Lbl_Password;
        private System.Windows.Forms.TextBox Txt_User;
        private System.Windows.Forms.Label Lbl_UserName;
        private System.Windows.Forms.Label Lbl_Logo;
        private System.Windows.Forms.PictureBox Pb_Logo;
        private System.Windows.Forms.Button Btn_Exit;
        private System.Windows.Forms.TextBox Txt_Password;
        private System.Windows.Forms.Panel Pnl_Top;
    }
}

