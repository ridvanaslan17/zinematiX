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

namespace zinematiX.comV2.Yonetmen
{
    public partial class frmYonetmenListeEkrani : Form
    {
        public frmYonetmenListeEkrani()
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
        private void frmYonetmenListeEkrani_Activated(object sender, EventArgs e)
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Yonetmen ORDER BY ADSOYAD ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Yonetmen.yonetmenTemplate template = new Yonetmen.yonetmenTemplate();
                template.Lbl_Name.Text = dr["ADSOYAD"].ToString();
                template.Lbl_Image.Text = dr["RESIM"].ToString();
                string cinsiyet = dr["CINSIYET"].ToString();
                if (cinsiyet == "0")
                {
                    cinsiyet = "ERKEK";
                }
                else
                {
                    cinsiyet = "KADIN";
                }
                template.Btn_Cinsiyet.Text = cinsiyet;
                template.Btn_Yas.Text = dr["YAS"].ToString();
                template.Btn_Bio.Text = dr["BIYOGRAFI"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
                fLP_List.Controls.Add(template);
            }
            baglanti.Close();
        }

        private void Txt_Search_TextChanged(object sender, EventArgs e)
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Yonetmen WHERE ADSOYAD LIKE '%" + Txt_Search.Text + "%' collate Latin1_General_CI_AI ORDER BY ADSOYAD ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Yonetmen.yonetmenTemplate template = new Yonetmen.yonetmenTemplate();
                template.Lbl_Name.Text = dr["ADSOYAD"].ToString();
                string cinsiyet = dr["CINSIYET"].ToString();
                if (cinsiyet == "0")
                {
                    cinsiyet = "ERKEK";
                }
                else
                {
                    cinsiyet = "KADIN";
                }
                template.Btn_Cinsiyet.Text = cinsiyet;
                template.Btn_Yas.Text = dr["YAS"].ToString();
                template.Btn_Bio.Text = dr["BIYOGRAFI"].ToString();
                template.Lbl_Image.Text = dr["RESIM"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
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

        private void frmYonetmenListeEkrani_Load(object sender, EventArgs e)
        {
            fLP_List.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Yonetmen WHERE ADSOYAD LIKE '%" + Txt_Search.Text + "%' collate Latin1_General_CI_AI ORDER BY ADSOYAD ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Yonetmen.yonetmenTemplate template = new Yonetmen.yonetmenTemplate();
                template.Lbl_Name.Text = dr["ADSOYAD"].ToString();
                string cinsiyet = dr["CINSIYET"].ToString();
                if (cinsiyet == "0")
                {
                    cinsiyet = "ERKEK";
                }
                else
                {
                    cinsiyet = "KADIN";
                }
                template.Btn_Cinsiyet.Text = cinsiyet;
                template.Btn_Yas.Text = dr["YAS"].ToString();
                template.Btn_Bio.Text = dr["BIYOGRAFI"].ToString();
                template.Lbl_Image.Text = dr["RESIM"].ToString();
                template.Lbl_Id.Text = dr["ID"].ToString();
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