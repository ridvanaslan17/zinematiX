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
namespace zinematiX.comV2.Film
{
    public partial class frmFilmListeEkrani : Form
    {
        public frmFilmListeEkrani()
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

        private void frmFilmListeEkrani_Activated(object sender, EventArgs e)
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Film ORDER BY FILMADI ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Film.filmTemplate template = new Film.filmTemplate();
                template.Lbl_Name.Text = dr["FILMADI"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
                template.Lbl_Image.Text = dr["FILMAFISI"].ToString();

                template.Btn_Bicim.Text = dr["FILMBICIMI"].ToString();
                template.Btn_Detay.Text = dr["FILMDETAYI"].ToString();
                template.Btn_Oyuncu.Text = dr["FILMOYUNCU"].ToString();
                template.Btn_Ozellik.Text = dr["FILMOZELLIKLERI"].ToString();
                template.Btn_Tarih.Text = dr["FILMVIZTARIH"].ToString();
                template.Btn_Yonetmen.Text = dr["FILMYONETMEN"].ToString();
                template.Btn_Tur.Text = dr["FILMTURU"].ToString();
                template.Btn_Puan.Text = dr["FILMPUANI"].ToString();

                fLP_List.Controls.Add(template);
            }
            baglanti.Close();
        }

        private void Txt_Search_TextChanged(object sender, EventArgs e)
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Film WHERE FILMADI LIKE '%" + Txt_Search.Text + "%' collate Latin1_General_CI_AI ORDER BY FILMADI ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Film.filmTemplate template = new Film.filmTemplate();
                template.Lbl_Name.Text = dr["FILMADI"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
                template.Lbl_Image.Text = dr["FILMAFISI"].ToString();
                template.Btn_Bicim.Text = dr["FILMBICIMI"].ToString();
                template.Btn_Detay.Text = dr["FILMDETAYI"].ToString();
                template.Btn_Oyuncu.Text = dr["FILMOYUNCU"].ToString();
                template.Btn_Ozellik.Text = dr["FILMOZELLIKLERI"].ToString();
                template.Btn_Tarih.Text = dr["FILMVIZTARIH"].ToString();
                template.Btn_Yonetmen.Text = dr["FILMYONETMEN"].ToString();
                template.Btn_Tur.Text = dr["FILMTURU"].ToString();
                template.Btn_Puan.Text = dr["FILMPUANI"].ToString();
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
                panel6.BackColor = Color.FromArgb(73, 110, 125);
            }
            else
            {
                fLP_List.Visible = true;
                pnl_Result.Visible = false;
                pnl_Result.Dock = DockStyle.Bottom;
                Btn_Close.BackColor = Color.White;
                Btn_Close.ForeColor = Color.FromArgb(73, 110, 125);
                panel6.BackColor = Color.White;
            }
        }

        private void frmFilmListeEkrani_Load(object sender, EventArgs e)
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Film WHERE FILMADI LIKE '%" + Txt_Search.Text + "%' collate Latin1_General_CI_AI ORDER BY FILMADI ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Film.filmTemplate template = new Film.filmTemplate();
                template.Lbl_Name.Text = dr["FILMADI"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
                template.Lbl_Image.Text = dr["FILMAFISI"].ToString();
                template.Btn_Bicim.Text = dr["FILMBICIMI"].ToString();
                template.Btn_Detay.Text = dr["FILMDETAYI"].ToString();
                template.Btn_Oyuncu.Text = dr["FILMOYUNCU"].ToString();
                template.Btn_Ozellik.Text = dr["FILMOZELLIKLERI"].ToString();
                template.Btn_Tarih.Text = dr["FILMVIZTARIH"].ToString();
                template.Btn_Yonetmen.Text = dr["FILMYONETMEN"].ToString();
                template.Btn_Tur.Text = dr["FILMTURU"].ToString();
                template.Btn_Puan.Text = dr["FILMPUANI"].ToString();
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
                panel6.BackColor = Color.FromArgb(73, 110, 125);
            }
            else
            {
                fLP_List.Visible = true;
                pnl_Result.Visible = false;
                pnl_Result.Dock = DockStyle.Bottom;
                Btn_Close.BackColor = Color.White;
                Btn_Close.ForeColor = Color.FromArgb(73, 110, 125);
                panel6.BackColor = Color.White;
            }
        }
    }
}
