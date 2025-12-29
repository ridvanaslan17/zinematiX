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
namespace zinematiX.comV2.Oyuncu
{
    public partial class frmOyuncuDuzenlemeEkrani : Form
    {
        public frmOyuncuDuzenlemeEkrani()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        public string id = "";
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

        private void frmOyuncuDuzenlemeEkrani_Load(object sender, EventArgs e)
        {
            bilgiGetir();
            if (Lbl_Read_Gender.Text == "0")
            {
                Rb_Man.Checked = true;
            }
            else
            {
                rB_Woman.Checked = true;
            }
            label1.Text = Lbl_Read_Image.Text;
        }
        void bilgiGetir()
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Oyuncu WHERE ID=@p1";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", id);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                string fullName = dr["ADSOYAD"].ToString().Trim();
                string[] bosluk;
                bosluk = fullName.Split();
                //MessageBox.Show(bosluk.Count().ToString());
                if (bosluk.Count() - 1 == 1)
                {
                    Txt_Name.Text = bosluk[0];
                    Txt_Surname.Text = bosluk[1];
                }
                else if (bosluk.Count() - 1 == 2)
                {
                    Txt_Name.Text = bosluk[0] + " " + bosluk[1];
                    Txt_Surname.Text = bosluk[2];
                }

                Lbl_Read_Age.Text = dr["YAS"].ToString();
                Lbl_Read_Gender.Text = dr["CINSIYET"].ToString();
                Pb_Select_Photo.ImageLocation = dr["RESIM"].ToString();
                Lbl_Read_Image.Text = dr["RESIM"].ToString();
                Txt_Biografi.Text = dr["BIYOGRAFI"].ToString();
            }
            baglanti.Close();
        }

        private void Rb_Man_CheckedChanged(object sender, EventArgs e)
        {
            Lbl_Read_Gender.Text = "0";
            Rb_Man.ForeColor = Color.FromArgb(23, 125, 199);
            rB_Woman.ForeColor = Color.FromArgb(73, 110, 125);
            Pb_Man_Icon.Image = Properties.Resources.MaleHover;
            Pb_Woman_Icon.Image = Properties.Resources.Female;
        }

        private void rB_Woman_CheckedChanged(object sender, EventArgs e)
        {
            Lbl_Read_Gender.Text = "1";
            Pb_Man_Icon.Image = Properties.Resources.Male;
            Pb_Woman_Icon.Image = Properties.Resources.FemaleHover;
            Rb_Man.ForeColor = Color.FromArgb(73, 110, 125);
            rB_Woman.ForeColor = Color.FromArgb(206, 141, 123);
        }

        private void Btn_Oyuncu_Kayit_Click(object sender, EventArgs e)
        {
            yasHesaplama();
            if (gelenYas >= 18)
            {
                ResimKopyalaAltKlasore("OYUNCU");
                update();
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
                Lbl_Read_Age.Text = gelenYas.ToString();
            }
        }
        void update()
        {
            baglanti.Open();
            string sorgu = "UPDATE Tbl_Oyuncu SET ADSOYAD=@p1,CINSIYET=@p2,YAS=@p3,BIYOGRAFI=@p4, RESIM=@p5 WHERE ID=@p6";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", Txt_Name.Text.ToUpper() + " " + Txt_Surname.Text.ToUpper());
            command.Parameters.AddWithValue("@p2", Lbl_Read_Gender.Text);
            command.Parameters.AddWithValue("@p3", gelenYas);
            command.Parameters.AddWithValue("@p4", Txt_Biografi.Text.ToUpper());
            command.Parameters.AddWithValue("@p5", Lbl_Read_Image.Text.ToString());
            command.Parameters.AddWithValue("@p6", Convert.ToInt16(id));
            command.ExecuteNonQuery();
            baglanti.Close();
            bilgiGetir();
            MessageBox.Show("YÖNETMEN KAYDI BAŞARILI BİR ŞEKİLDE GÜNCELLENDİ!");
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
                
                resimYolu = Lbl_Read_Image.Text;
                // Kaynak dosyanın adı
                string dosyaAdi = Path.GetFileName(resimYolu);

                // Hedef dosya yolu
                string hedefDosyaYolu = Path.Combine(altKlasorYolu, dosyaAdi);

                // Dosyayı kopyala
                File.Copy(resimYolu, hedefDosyaYolu, overwrite: true);
                Lbl_Read_Image.Text = hedefDosyaYolu;
                File.Delete(label1.Text);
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
                Lbl_Read_Image.Text = ofd.FileName;
            }
        }
    }
}
