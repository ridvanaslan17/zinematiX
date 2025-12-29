using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zinematiX.comV2.Film
{
    public partial class frmFilmDuzenlemeEkrani : Form
    {
        public frmFilmDuzenlemeEkrani()
        {
            InitializeComponent();
        } 
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        public string gelenID = "";

        void oyuncuListesiOlustur()
        {
            fLP_List_Oyuncu.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Oyuncu ORDER BY ADSOYAD ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Film.filmOyuncuListesiTemplate template = new Film.filmOyuncuListesiTemplate();
                template.Btn_Name.Text = dr["ADSOYAD"].ToString();
                template.Lbl_ID.Text = dr["ID"].ToString();
                fLP_List_Oyuncu.Controls.Add(template);
            }
            baglanti.Close();
        }
        void yonetmenListesiOlustur()
        {
            fLP_List_Yonetmen.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Yonetmen ORDER BY ADSOYAD ASC";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                Film.filmYonetmenListesiTemplate template = new Film.filmYonetmenListesiTemplate();
                template.Btn_Name.Text = dr["ADSOYAD"].ToString();
                template.Lbl_ID.Text = dr["ID"].ToString();
                fLP_List_Yonetmen.Controls.Add(template);
            }
            baglanti.Close();
        }
        private void frmFilmDuzenlemeEkrani_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Film WHERE ID=@ID";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@ID",gelenID);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                Txt_Film_Name.Text = dr["FILMADI"].ToString();
                Txt_Film_Detay.Text = dr["FILMDETAYI"].ToString();
                Lbl_Select_Tur.Text = dr["FILMTURU"].ToString();


                foreach (string tur in Lbl_Select_Tur.Text.Split(','))
                {
                    if (tur != "")
                    {
                        List_Tur.Items.Add(tur);
                    }
                }

                foreach (Control item in Gb_Film_Turu.Controls)
                {
                    if (item is Button)
                    {
                        if (List_Tur.Items.Contains(item.Text))
                        {
                            item.BackColor = Color.FromArgb(73, 110, 125);
                            item.ForeColor = Color.White;

                        }
                        else
                        {
                            item.ForeColor = Color.FromArgb(73, 110, 125);
                            item.BackColor = Color.White;
                        }
                    }
                }

                Lbl_Select_Ozellik.Text = dr["FILMOZELLIKLERI"].ToString();
                foreach (string ozellik in Lbl_Select_Ozellik.Text.Split(','))
                {
                    if (ozellik != "")
                    {
                        List_Ozellik.Items.Add(ozellik);
                    }
                }

                foreach (Control item in Gb_Film_Ozellik.Controls)
                {
                    if (item is Button)
                    {
                        if (List_Ozellik.Items.Contains(item.Text))
                        {
                            item.BackColor = Color.FromArgb(221, 130, 93);
                            item.ForeColor = Color.White;

                        }
                        else
                        {
                            item.ForeColor = Color.FromArgb(221, 130, 93);
                            item.BackColor = Color.White;
                        }
                    }
                }

                Lbl_Select_Bicim.Text = dr["FILMBICIMI"].ToString();
                foreach (string bicim in Lbl_Select_Bicim.Text.Split(','))
                {
                    if (bicim != "")
                    {
                        List_Bicim.Items.Add(bicim);
                    }
                }

                foreach (Control item in Gb_Film_Bicim.Controls)
                {
                    if (item is Button)
                    {
                        if (List_Bicim.Items.Contains(item.Text))
                        {
                            item.BackColor = Color.FromArgb(68, 80, 70);
                            item.ForeColor = Color.White;
                        }
                        else
                        {
                            item.ForeColor = Color.FromArgb(68, 80, 70);
                            item.BackColor = Color.White;
                        }
                    }
                }

                Lbl_Rating.Text = dr["FILMPUANI"].ToString();

                foreach (RadioButton item in Gb_Film_Puani.Controls)
                {
                    if (Lbl_Rating.Text.Trim() == item.Text)
                    {
                        item.Checked = true;
                    }
                    else
                    {
                        item.Checked = false;
                    }
                }

                Lbl_Select_Tarih.Text = dr["FILMVIZTARIH"].ToString();
                string[] tarihParts = Lbl_Select_Tarih.Text.Split('.');
                nud_Day.Value = Convert.ToInt16(tarihParts[0]);
                nud_Month.Value = Convert.ToInt16(tarihParts[1]);
                nud_Year.Value = Convert.ToInt16(tarihParts[2]);


                Lbl_Select_Yonetmen.Text = dr["FILMYONETMEN"].ToString();
                foreach (string yonetmen in Lbl_Select_Yonetmen.Text.Split(','))
                {
                    if (yonetmen != "")
                    {
                        List_Yonetmen.Items.Add(yonetmen);
                    }
                }
            }
            baglanti.Close();

            oyuncuListesiOlustur();
            yonetmenListesiOlustur();
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Rb_Checed_Control(object sender, EventArgs e)
        {
            RadioButton rbCheced = (RadioButton)sender;
            Lbl_Rating.Text = rbCheced.Text;
        }

        private void Btn_Film_Kayit_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Lbl_Rating.Text);
        }

    }
}
