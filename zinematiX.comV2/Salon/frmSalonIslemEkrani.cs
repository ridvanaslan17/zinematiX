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

namespace zinematiX.comV2.Salon
{
    public partial class frmSalonIslemEkrani : Form
    {
        public frmSalonIslemEkrani()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Btn_Close_MouseMove(object sender, MouseEventArgs e)
        {
            Btn_Close.BackColor = Color.FromArgb(206, 141, 123);
            Btn_Close.ForeColor = Color.White;
        }

        private void Btn_Close_MouseLeave(object sender, EventArgs e)
        {
            Btn_Close.BackColor = Color.White;
            Btn_Close.ForeColor = Color.FromArgb(73, 110, 125);
        }
        void insert()
        {
            baglanti.Open();
            SqlCommand command = new SqlCommand("INSERT INTO Tbl_Salon (SALONADI,KOLTUKSAYISI) VALUES (@p1,@p2)", baglanti);
            command.Parameters.AddWithValue("@p1", Txt_Name.Text.ToUpper());
            command.Parameters.AddWithValue("@p2", Cb_Chair_Count.Text);
            command.ExecuteNonQuery();
            baglanti.Close();
            inputClear();
            MessageBox.Show("SALON KAYIT İŞLEMİ BAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİ!");
        }
        void inputClear()
        {
            Txt_Name.Text = "";
            Cb_Chair_Count.Text = "";
            Txt_Name.Focus();
        }
        private void Btn_Yonetmen_Kayit_Click(object sender, EventArgs e)
        {
            if (Txt_Name.Text!="" && Cb_Chair_Count.Text!="")
            {
                insert();
                doldur();
            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI DOLDURUNUZ!");
            }
        }

        private void frmSalonIslemEkrani_Load(object sender, EventArgs e)
        {
            doldur();
            for (int i = 1; i < 201; i++)
            {
                Cb_Chair_Count.Items.Add(i.ToString());
            }
        }
        void doldur()
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Salon ORDER BY SALONADI ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Salon.salonTemplate template = new Salon.salonTemplate();
                template.Lbl_Name.Text = dr["SALONADI"].ToString();
                template.Lbl_Count.Text = dr["KOLTUKSAYISI"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
                template.Txt_Name.Text = dr["SALONADI"].ToString();
                template.Cb_Chair_Count.Text = dr["KOLTUKSAYISI"].ToString();
                fLP_List.Controls.Add(template);
            }
            baglanti.Close();
            int countList = fLP_List.Controls.Count;
            if (countList == 0)
            {
                fLP_List.Visible = false;
                pnl_Result.Visible = true;
                pnl_Result.Dock = DockStyle.Fill;
                Btn_Close.BackColor = Color.FromArgb(248, 252, 245);
                Btn_Close.ForeColor = Color.FromArgb(73, 110, 125);
            }
            else
            {
                fLP_List.Visible = true;
                pnl_Result.Visible = false;
                pnl_Result.Dock = DockStyle.Bottom;
                Btn_Close.BackColor = Color.White;
                Btn_Close.ForeColor = Color.FromArgb(73, 110, 125);
            }
        }

        private void frmSalonIslemEkrani_Activated(object sender, EventArgs e)
        {
            doldur();
        }
    }
}
