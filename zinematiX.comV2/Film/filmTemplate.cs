using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace zinematiX.comV2.Film
{
    public partial class filmTemplate : UserControl
    {
        public filmTemplate()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void pb_Detil_Click(object sender, EventArgs e)
        {
            if (this.Height == 80)
            {
                this.Height = 460;
                pb_Detil.Image = Properties.Resources.Up;
                Pb_UserPhoto.ImageLocation = Lbl_Image.Text.ToString();
                Pb_UserPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                Lbl_Name.Location = new Point(122, 9);
                Pb_UserPhoto.Width = 120;
                pb_Update.Visible = true;
                pb_Delete.Visible = true;

                b1.Visible = true;
                b2.Visible = true;
                b3.Visible = true;
                b4.Visible = true;
                b5.Visible = true;
                b6.Visible = true;
                b7.Visible = true;
                b8.Visible = true;

                Btn_Bicim.Visible = true;
                Btn_Detay.Visible = true;
                Btn_Oyuncu.Visible = true;
                Btn_Ozellik.Visible = true;
                Btn_Tarih.Visible = true;
                Btn_Tur.Visible = true;
                Btn_Yonetmen.Visible = true;
                Btn_Puan.Visible = true;
            }
            else
            {
                this.Height = 80;
                pb_Detil.Image = Properties.Resources.Down;
                Pb_UserPhoto.Image = Properties.Resources.MovieList;
                Pb_UserPhoto.SizeMode = PictureBoxSizeMode.CenterImage;
                Lbl_Name.Location = new Point(86, 9);
                Pb_UserPhoto.Width = 80;
                pb_Update.Visible = false;
                pb_Delete.Visible = false;

                b1.Visible = false;
                b2.Visible = false;
                b3.Visible = false;
                b4.Visible = false;
                b5.Visible = false;
                b6.Visible = false;
                b7.Visible = false;
                b8.Visible = false;

                Btn_Bicim.Visible = false;
                Btn_Detay.Visible = false;
                Btn_Oyuncu.Visible = false;
                Btn_Ozellik.Visible = false;
                Btn_Tarih.Visible = false;
                Btn_Tur.Visible = false;
                Btn_Yonetmen.Visible = false;
                Btn_Puan.Visible = false;

            }
        }
        private void pb_Update_MouseMove(object sender, MouseEventArgs e)
        {
            pb_Update.Image = Properties.Resources.UpdateHover;
        }

        private void pb_Update_MouseLeave(object sender, EventArgs e)
        {
            pb_Update.Image = Properties.Resources.Update;
        }
        private void pb_Delete_MouseMove(object sender, MouseEventArgs e)
        {
            pb_Delete.Image = Properties.Resources.deleteHover;
        }

        private void pb_Delete_MouseLeave(object sender, EventArgs e)
        {
            pb_Delete.Image = Properties.Resources.DELETE;
        }
        private void pb_Delete_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            string sorgu = "DELETE FROM Tbl_Film WHERE ID=@p1";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", Lbl_Id.Text);
            command.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("FİLM KAYDI BAŞARILI BİR ŞEKİLDE SİLİNDİ!");
            this.Hide();
        }

        private void pb_Update_Click(object sender, EventArgs e)
        {
            Film.frmFilmDuzenlemeEkrani frm = new Film.frmFilmDuzenlemeEkrani();
            frm.gelenID = Lbl_Id.Text;
            frm.ShowDialog();
        }
    }
}
