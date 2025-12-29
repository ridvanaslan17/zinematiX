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
namespace zinematiX.comV2.Yonetmen
{
    public partial class frmYonetmenKayitEkrani : Form
    {
        public frmYonetmenKayitEkrani()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public string cinsiyet = "0";
        private void Rb_Man_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "0";
            Rb_Man.ForeColor = Color.FromArgb(23, 125, 199);
            rB_Woman.ForeColor = Color.FromArgb(73, 110, 125);
            Pb_Man_Icon.Image = Properties.Resources.MaleHover;
            Pb_Woman_Icon.Image = Properties.Resources.Female;
        }

        private void rB_Woman_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "1";
            Pb_Man_Icon.Image = Properties.Resources.Male;
            Pb_Woman_Icon.Image = Properties.Resources.FemaleHover;
            Rb_Man.ForeColor = Color.FromArgb(73, 110, 125);
            rB_Woman.ForeColor = Color.FromArgb(206, 141, 123);
        }
        string resimYolu = "";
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
        public int gelenYas = 0;
        void yasHesaplama()
        {
            if (nud_Month.Value == 2)
            {
                nud_Day.Maximum = 28;
            }
            if (nud_Month.Value == 1 || nud_Month.Value == 3 || nud_Month.Value == 5 || nud_Month.Value == 7 || nud_Month.Value == 8 || nud_Month.Value == 10 || nud_Month.Value == 12)
            {
                nud_Day.Maximum = 31;
            }
            if (nud_Month.Value == 4 || nud_Month.Value == 6 || nud_Month.Value == 9 || nud_Month.Value == 10)
            {
                nud_Day.Maximum = 30;
            }
            string secilenTarih = nud_Day.Value.ToString() + "-" + nud_Month.Value.ToString() + "-" + nud_Year.Value.ToString();
            DateTime dogumTarihi = Convert.ToDateTime(secilenTarih);
            DateTime bugununTarihi = DateTime.Today;
            int yas = bugununTarihi.Year - dogumTarihi.Year;
            if (yas < 0)
            {
                MessageBox.Show("YAŞINIZ NEGATİF OLAMAZ!");
            }
            else if (yas < 18)
            {
                MessageBox.Show("YAŞINIZ 18'den KÜÇÜKTÜR!");
            }
            else
            {
                gelenYas = yas;
            }
        }

        private void Txt_Biografi_TextChanged(object sender, EventArgs e)
        {
            int characterCount = Txt_Biografi.Text.Length;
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
        void inputClear()
        {
            Txt_Name.Text = "";
            Txt_Surname.Text = "";
            Txt_Biografi.Text = "";
            nud_Day.Value = 1;
            nud_Month.Value = 1;
            nud_Year.Value = 2000;
            Lbl_Count.Text = "300";
            Lbl_Count.ForeColor = Color.FromArgb(68, 80, 70);
            cinsiyet = "0";
            Rb_Man.Checked = true;
            Rb_Man.ForeColor = Color.FromArgb(23, 125, 199);
            rB_Woman.ForeColor = Color.FromArgb(73, 110, 125);
            Pb_Man_Icon.Image = Properties.Resources.MaleHover;
            Pb_Woman_Icon.Image = Properties.Resources.Female;
            gelenYas = 0;
            resimYolu = "";
            Pb_Select_Photo.Image = Properties.Resources.NoPhoto;
        }

        void insert()
        {
            if (Txt_Name.Text != "" && Txt_Surname.Text != "" && Txt_Biografi.Text != "" && resimYolu != "")
            {
                yasHesaplama();
                if (gelenYas >= 18)
                {
                    string adSoyad = Txt_Name.Text.ToUpper() + " " + Txt_Surname.Text.ToUpper();
                    baglanti.Open();
                    SqlCommand command = new SqlCommand("INSERT INTO Tbl_Yonetmen (ADSOYAD,CINSIYET,YAS,BIYOGRAFI,RESIM) VALUES (@p1,@p2,@p3,@p4,@p5)", baglanti);
                    command.Parameters.AddWithValue("@p1", adSoyad);
                    command.Parameters.AddWithValue("@p2", cinsiyet);
                    command.Parameters.AddWithValue("@p3", gelenYas.ToString());
                    command.Parameters.AddWithValue("@p4", Txt_Biografi.Text.ToUpper());
                    command.Parameters.AddWithValue("@p5", resimYolu);
                    command.ExecuteNonQuery();
                    baglanti.Close();
                    inputClear();
                    MessageBox.Show("YÖNETMEN KAYIT İŞLEMİ BAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİ!");
                }

            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI EKSİKSİZ DOLDURUN!");
            }
        }
        private void Btn_Yonetmen_Kayit_Click(object sender, EventArgs e)
        {
            ResimKopyalaAltKlasore("YONETMEN");
            
            insert();
        }

        private void frmYonetmenKayitEkrani_Load(object sender, EventArgs e)
        {
            Txt_Name.Focus();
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
    }
}
