using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace zinematiX.comV2
{
    public partial class frmLoginEkrani : Form
    {
        public frmLoginEkrani()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        int number1, number2, operation, result;
        string operationStill = "";
        void securityCodeCreate()
        {
            Random randomCreate = new Random();

            number1 = randomCreate.Next(1, 10);
            number2 = randomCreate.Next(1, 5);

            operation = randomCreate.Next(1, 3);

            if (operation == 1)
            {
                result = number1 + number2;
                operationStill = " + ";
            }
            else if (operation == 2)
            {
                result = number1 - number2;
                operationStill = " - ";
            }

            Txt_Security_Code.Text = result.ToString();

            Lbl_Security_Code.Text = number1.ToString() + operationStill + number2.ToString() + " = ?";
        }
        private void frmLoginEkrani_Load(object sender, EventArgs e)
        {
            securityCodeCreate();
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void Btn_Login_MouseMove(object sender, MouseEventArgs e)
        {
            Btn_Login.Text = "GİRİŞ YAP -->";
        }
        private void Btn_Login_MouseLeave(object sender, EventArgs e)
        {
            Btn_Login.Text = "GİRİŞ YAP";
        }

        private void Btn_Exit_MouseMove(object sender, MouseEventArgs e)
        {
            Btn_Exit.BackColor = Color.FromArgb(206, 141, 123);
            Btn_Exit.ForeColor = Color.White;
        }

        private void Btn_Exit_MouseLeave(object sender, EventArgs e)
        {
            Btn_Exit.BackColor = Color.White;
            Btn_Exit.ForeColor = Color.FromArgb(73, 110, 125);
        }

        private void Pb_Password_Click(object sender, EventArgs e)
        {
            if (Txt_Password.UseSystemPasswordChar == false)
            {
                Txt_Password.UseSystemPasswordChar = true;
                Pb_Password.Image = Properties.Resources.Hide;
                Txt_Password.ForeColor = Color.FromArgb(68, 80, 70);
            }
            else
            {
                Txt_Password.UseSystemPasswordChar = false;
                Pb_Password.Image = Properties.Resources.Show;
                Txt_Password.ForeColor = Color.FromArgb(220, 161, 83);
            }
        }

        private void Pb_Change_Code_Click(object sender, EventArgs e)
        {
            securityCodeCreate();
        }

        private void Btn_Login_Click(object sender, EventArgs e)
        {
            if (Txt_User.Text != "" && Txt_Password.Text != "" && Txt_Security_Code.Text != "")//Alanlar boş değilse yani veri girişi yapılmış ise
            {
                if (Txt_Security_Code.Text.Trim() == result.ToString())
                {
                    //giriş yap
                    //giriş işlemleri gerçekleştirilecektir.
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("select * from Tbl_Kullanici WHERE KADI=@p1 collate SQL_Latin1_General_CP1_CS_AS AND KSIFRE=@p2 collate SQL_Latin1_General_CP1_CS_AS", baglanti);
                    komut.Parameters.AddWithValue("@p1", Txt_User.Text);
                    komut.Parameters.AddWithValue("@p2", Txt_Password.Text);
                    SqlDataReader oku = komut.ExecuteReader();
                    if (oku.Read())
                    {
                        frmProgramAnaEkrani frm = new frmProgramAnaEkrani();
                        frm.Show();
                        this.Hide();
                    }
                    else
                    {
                        araclariTemizle();
                        MessageBox.Show("KULLANICI KAYDI BULUNAMADI!");
                    }
                    baglanti.Close();
                }
                else
                {
                    MessageBox.Show("GÜVENLİK KODU HATALIDIR!!!");
                }
            }
            else
            {

                MessageBox.Show("LÜTFEN TÜM ALANLARI EKSİKSİZ BİR ŞEKİLDE DOLDURUNUZ!");
            }
        }
        void araclariTemizle()
        {
            Txt_User.Text = "";
            Txt_Password.Text = "";
            Txt_Security_Code.Text = "";
            Txt_Password.UseSystemPasswordChar = true;
            Pb_Password.Image = Properties.Resources.Hide;
            Txt_Password.ForeColor = Color.FromArgb(68, 80, 70);
            securityCodeCreate();
            Txt_User.Focus();
        }
    }
}
