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
using System.IO;

namespace zinematiX.comV2.Film
{
    public partial class frmFilmKayitEkrani : Form
    {
        public frmFilmKayitEkrani()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void Btn_Close_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand command = new SqlCommand("DELETE FROM Tbl_Gecici",baglanti);
            command.ExecuteNonQuery();
            baglanti.Close();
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
        private void Btn_Type_Clicked(object sender, EventArgs e)
        {
            Button Btn_Selected = (Button)sender;
            //ACTİON
            if (Btn_Selected.Name == "Btn_Action")
            {
                if (Btn_Action.BackColor == Color.FromArgb(73, 110, 125))
                {
                    Btn_Action.ForeColor = Color.FromArgb(73, 110, 125);
                    Btn_Action.BackColor = Color.White;
                }
                else
                {
                    Btn_Action.BackColor = Color.FromArgb(73, 110, 125);
                    Btn_Action.ForeColor = Color.White;
                }
            }
            //HORROR
            if (Btn_Selected.Name == "Btn_Horror")
            {
                if (Btn_Horror.BackColor == Color.FromArgb(73, 110, 125))
                {
                    Btn_Horror.ForeColor = Color.FromArgb(73, 110, 125);
                    Btn_Horror.BackColor = Color.White;
                }
                else
                {
                    Btn_Horror.BackColor = Color.FromArgb(73, 110, 125);
                    Btn_Horror.ForeColor = Color.White;
                }
            }
        }

        private void Btn_Propertie_Clicked(object sender, EventArgs e)
        {
            Button Btn_Selected = (Button)sender;
            //ACTİON
            if (Btn_Selected.Name == "Btn_Genel")
            {
                if (Btn_Genel.BackColor == Color.FromArgb(221, 130, 93))
                {
                    Btn_Genel.ForeColor = Color.FromArgb(221, 130, 93);
                    Btn_Genel.BackColor = Color.White;
                }
                else
                {
                    Btn_Genel.BackColor = Color.FromArgb(221, 130, 93);
                    Btn_Genel.ForeColor = Color.White;
                }
            }
             if (Btn_Selected.Name == "Btn_KorkuSiddet")
            {
                if (Btn_KorkuSiddet.BackColor == Color.FromArgb(221, 130, 93))
                {
                    Btn_KorkuSiddet.ForeColor = Color.FromArgb(221, 130, 93);
                    Btn_KorkuSiddet.BackColor = Color.White;
                }
                else
                {
                    Btn_KorkuSiddet.BackColor = Color.FromArgb(221, 130, 93);
                    Btn_KorkuSiddet.ForeColor = Color.White;
                }
            }

             if (Btn_Selected.Name == "Btn_Olumsuz")
             {
                 if (Btn_Olumsuz.BackColor == Color.FromArgb(221, 130, 93))
                 {
                     Btn_Olumsuz.ForeColor = Color.FromArgb(221, 130, 93);
                     Btn_Olumsuz.BackColor = Color.White;
                 }
                 else
                 {
                     Btn_Olumsuz.BackColor = Color.FromArgb(221, 130, 93);
                     Btn_Olumsuz.ForeColor = Color.White;
                 }
             }
             if (Btn_Selected.Name == "Btn_Cinsellik")
             {
                 if (Btn_Cinsellik.BackColor == Color.FromArgb(221, 130, 93))
                 {
                     Btn_Cinsellik.ForeColor = Color.FromArgb(221, 130, 93);
                     Btn_Cinsellik.BackColor = Color.White;
                 }
                 else
                 {
                     Btn_Cinsellik.BackColor = Color.FromArgb(221, 130, 93);
                     Btn_Cinsellik.ForeColor = Color.White;
                 }
             }
        }

        private void Btn_Format_Clicked(object sender, EventArgs e)
        {
            
            Button Btn_Selected = (Button)sender;
            //ACTİON
            if (Btn_Selected.Name == "Btn_Original")
            {
                if (Btn_Original.BackColor == Color.FromArgb(68, 80, 70))
                {
                    Btn_Original.ForeColor = Color.FromArgb(68, 80, 70);
                    Btn_Original.BackColor = Color.White;
                }
                else
                {
                    Btn_Original.BackColor = Color.FromArgb(68, 80, 70);
                    Btn_Original.ForeColor = Color.White;
                }
            }
            //TURKISH
            if (Btn_Selected.Name == "Btn_Turkish")
            {
                if (Btn_Turkish.BackColor == Color.FromArgb(68, 80, 70))
                {
                    Btn_Turkish.ForeColor = Color.FromArgb(68, 80, 70);
                    Btn_Turkish.BackColor = Color.White;
                }
                else
                {
                    Btn_Turkish.BackColor = Color.FromArgb(68, 80, 70);
                    Btn_Turkish.ForeColor = Color.White;
                }
            }
            //SUBTITLE
            if (Btn_Selected.Name == "Btn_Subtitle")
            {
                if (Btn_Subtitle.BackColor == Color.FromArgb(68, 80, 70))
                {
                    Btn_Subtitle.ForeColor = Color.FromArgb(68, 80, 70);
                    Btn_Subtitle.BackColor = Color.White;
                }
                else
                {
                    Btn_Subtitle.BackColor = Color.FromArgb(68, 80, 70);
                    Btn_Subtitle.ForeColor = Color.White;
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int characterCount = Txt_Film_Detay.Text.Length;
            int down = 300 - characterCount;
            Lbl_Count.Text = down.ToString();
            if (down >= 20)
            {
                Lbl_Count.ForeColor = Color.FromArgb(68, 80, 70);
            }
            if (down <= 20)
            {
                Lbl_Count.ForeColor = Color.FromArgb(242, 140, 15);
            }
            if (down <= 10)
            {
                Lbl_Count.ForeColor = Color.FromArgb(247, 71, 59);
            }
        }

        private void Btn_Film_Kayit_Click(object sender, EventArgs e)
        {
            secilenYonetmenListesi();
            secilenOyuncuListesi();
            ResimKopyalaAltKlasore("FİLM AFİŞ");
            KontrolveKayit();
            insert();
        }

        void secilenYonetmenListesi()
        {
            string secilenYonetmen = "";
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Gecici WHERE KATEGORI='2'";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                secilenYonetmen += "," + dr["ADSOYAD"].ToString();
            }
            baglanti.Close();

            if (secilenYonetmen.Length > 1)
            {
                Lbl_Select_Yonetmen.Text = secilenYonetmen.Substring(1);
            }
            else
            {
                Lbl_Select_Yonetmen.Text = secilenYonetmen;
            }

        }
        void secilenOyuncuListesi()
        {
            string secilenOyuncu = "";
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Gecici WHERE KATEGORI='1'";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                secilenOyuncu += "," + dr["ADSOYAD"].ToString();
            }
            baglanti.Close();

            if (secilenOyuncu.Length > 1)
            {
                Lbl_Select_Oyuncu.Text = secilenOyuncu.Substring(1);
            }
            else
            {
                Lbl_Select_Oyuncu.Text = secilenOyuncu;
            }
           
        }
        void insert()
        {
            if (Txt_Film_Name.Text != "" && Lbl_Select_Oyuncu.Text != "null" && Lbl_Select_Yonetmen.Text != "null" && Txt_Film_Detay.Text != "" && Lbl_Select_Tarih.Text != "null" && resimYolu != "" && Lbl_Select_Tur.Text != "null" && Lbl_Select_Ozellik.Text != "null" && Lbl_Select_Bicim.Text != "null")
            {
                    baglanti.Open();
                    SqlCommand command = new SqlCommand("INSERT INTO Tbl_Film (FILMADI,FILMTURU,FILMOZELLIKLERI,FILMBICIMI,FILMPUANI,FILMYONETMEN,FILMOYUNCU,FILMVIZTARIH,FILMAFISI,FILMDETAYI) VALUES (@FILMADI,@FILMTURU,@FILMOZELLIKLERI,@FILMBICIMI,@FILMPUANI,@FILMYONETMEN,@FILMOYUNCU,@FILMVIZTARIH,@FILMAFISI,@FILMDETAYI)", baglanti);
                    command.Parameters.AddWithValue("@FILMADI", Txt_Film_Name.Text.ToUpper());
                    command.Parameters.AddWithValue("@FILMTURU", Lbl_Select_Tur.Text);
                    command.Parameters.AddWithValue("@FILMOZELLIKLERI", Lbl_Select_Ozellik.Text);
                    command.Parameters.AddWithValue("@FILMBICIMI", Lbl_Select_Bicim.Text);
                    command.Parameters.AddWithValue("@FILMPUANI", Lbl_Rating.Text);
                    command.Parameters.AddWithValue("@FILMYONETMEN", Lbl_Select_Yonetmen.Text);
                    command.Parameters.AddWithValue("@FILMOYUNCU", Lbl_Select_Oyuncu.Text);
                    command.Parameters.AddWithValue("@FILMVIZTARIH", Lbl_Select_Tarih.Text);
                    command.Parameters.AddWithValue("@FILMAFISI", resimYolu);
                    command.Parameters.AddWithValue("@FILMDETAYI", Txt_Film_Detay.Text);
                    command.ExecuteNonQuery();
                    baglanti.Close();
                    //inputClear();
                    MessageBox.Show("FİLM KAYIT İŞLEMİ BAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİ!");
                    this.Controls.Clear();
                    this.InitializeComponent();

            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI EKSİKSİZ DOLDURUN!");
            }
        }
        void KontrolveKayit()
        {
            string filmTuru = "";
            foreach (Control arac in Gb_Film_Turu.Controls)
            {
                if (arac is Button)
                {
                    if (arac.BackColor != Color.White)
                    {
                        filmTuru += "," + arac.Text.ToString();
                    }
                }
            }
            if (filmTuru.Length > 1)
            {
                filmTuru = filmTuru.Substring(1);
                Lbl_Select_Tur.Text = filmTuru;
            }

            string filmOzellik = "";
            foreach (Control arac in Gb_Ozellik_Turu.Controls)
            {
                if (arac is Button)
                {
                    if (arac.BackColor != Color.White)
                    {
                        filmOzellik += "," + arac.Text.ToString();
                    }
                }
            }
            if (filmOzellik.Length > 1)
            {
                filmOzellik = filmOzellik.Substring(1);
                Lbl_Select_Ozellik.Text = filmOzellik;
            }

            string filmBicim = "";
            foreach (Control arac in Gb_Film_Bicim.Controls)
            {
                if (arac is Button)
                {
                    if (arac.BackColor != Color.White)
                    {
                        filmBicim += "," + arac.Text.ToString();
                    }
                }
            }
            if (filmBicim.Length > 1)
            {
                filmBicim = filmBicim.Substring(1);
                Lbl_Select_Bicim.Text = filmBicim;
            }


        }

        private void Rb_Checed_Control(object sender, EventArgs e)
        {
            RadioButton rbCheced=(RadioButton)sender;
            Lbl_Rating.Text = rbCheced.Text;
        }

        void today()
        {
            nud_Day.Value = DateTime.Today.Day;
            nud_Month.Value = DateTime.Today.Month;
            nud_Year.Value = DateTime.Today.Year;
        }

        string vizTarih = "";
        void vizTariHesapla()
        {
            vizTarih = nud_Day.Value + "-" + nud_Month.Value + "-" + nud_Year.Value;
            DateTime dvTarih = Convert.ToDateTime(vizTarih);
            DateTime dvToday = DateTime.Today;

            TimeSpan tms = dvTarih - dvToday;
            if (tms.TotalDays<0)
            {
                MessageBox.Show("GEÇMİŞ BİR TARİH SEÇİLDİ!");
                today();
                Lbl_Select_Tarih.Text = "null";
            }
           else if (tms.TotalDays == 0)
            {
                MessageBox.Show(Txt_Film_Name.Text.ToUpper()+" FİLMİ BUGÜN VİZYONDA!");
                Lbl_Select_Tarih.Text = dvTarih.ToShortDateString();
            }
            else
            {
                MessageBox.Show(Txt_Film_Name.Text.ToUpper()+" "+ tms.TotalDays.ToString()+" GÜN SONRA VİZYONDA!");
                Lbl_Select_Tarih.Text = dvTarih.ToShortDateString();
            }
            
        }
         private void DateControl_Click(object sender, EventArgs e)
        {
            vizTariHesapla();
        }

        private void frmFilmKayitEkrani_Load(object sender, EventArgs e)
        {
            today();
            yonetmenListesiOlustur();
            oyuncuListesiOlustur();
        }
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
        public string resimYolu = "";
        private void ResimKopyalaAltKlasore(string altKlasorAdi)
        {
            try
            {
                // Proje klasörünün yolunu al
                string projeKlasoru = AppDomain.CurrentDomain.BaseDirectory;

                // Ana klasörün adı (RESIMLER)
                string anaKlasorAdi = "RESIM";
                string anaKlasorYolu = Path.Combine(projeKlasoru, anaKlasorAdi);

                // Eğer ana klasör yoksa oluştur
                if (!Directory.Exists(anaKlasorYolu))
                {
                    Directory.CreateDirectory(anaKlasorYolu);
                }

                // Alt klasörün adı ve yolu
                string altKlasorYolu = Path.Combine(anaKlasorYolu, altKlasorAdi);

                // Eğer alt klasör yoksa oluştur
                if (!Directory.Exists(altKlasorYolu))
                {
                    Directory.CreateDirectory(altKlasorYolu);
                }

                // Kaynak dosyanın adı
                string dosyaAdi = Path.GetFileName(resimYolu);

                // Hedef dosya yolu
                string hedefDosyaYolu = Path.Combine(altKlasorYolu, dosyaAdi);

                // Dosyayı kopyala
                File.Copy(resimYolu, hedefDosyaYolu, overwrite: true);
                resimYolu = hedefDosyaYolu;
            }
            catch (Exception)
            { }
        }
        private void Btn_Select_Photo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "RESİM SEÇME EKRANI";
            ofd.Filter = "PNG | .*png | JPG-JPEG | .*jpg;.*jpeg | All Files | *.*";
            ofd.FilterIndex = 3;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Pb_Select_Photo.Image = new Bitmap(ofd.FileName);
                resimYolu = ofd.FileName;
            }
        }

        private void Txt_Search_Yonetmen_TextChanged(object sender, EventArgs e)
        {
            fLP_List_Yonetmen.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Yonetmen WHERE ADSOYAD LIKE '%" + Txt_Search_Yonetmen.Text + "%' collate Latin1_General_CI_AI ORDER BY ADSOYAD ASC";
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
            int countList = fLP_List_Yonetmen.Controls.Count;
            if (countList == 0)
            {
                fLP_List_Yonetmen.Visible = false;
                Pnl_Yonetmen_Info.Visible = true;
                Pnl_Yonetmen_Info.Dock = DockStyle.Fill;
            }
            else
            {
                fLP_List_Yonetmen.Visible = true;
                Pnl_Yonetmen_Info.Visible = false;
                Pnl_Yonetmen_Info.Dock = DockStyle.Bottom;
            }
        }

        private void Txt_Search_Oyuncu_TextChanged(object sender, EventArgs e)
        {
            fLP_List_Oyuncu.Controls.Clear();
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Oyuncu WHERE ADSOYAD LIKE '%" + Txt_Search_Oyuncu.Text + "%' collate Latin1_General_CI_AI ORDER BY ADSOYAD ASC";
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
            int countList = fLP_List_Oyuncu.Controls.Count;
            if (countList == 0)
            {
                fLP_List_Oyuncu.Visible = false;
                Pnl_Oyuncu_Info.Visible = true;
                Pnl_Oyuncu_Info.Dock = DockStyle.Fill;
            }
            else
            {
                fLP_List_Oyuncu.Visible = true;
                Pnl_Oyuncu_Info.Visible = false;
                Pnl_Oyuncu_Info.Dock = DockStyle.Bottom;
            }
        }

   

      
    }
}
