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

namespace zinematiX.comV2.Yonetmen
{
    public partial class yonetmenTemplate : UserControl
    {
        public yonetmenTemplate()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void pb_Detil_Click(object sender, EventArgs e)
        {
            if (this.Height==80)
            {
                this.Height = 180;
                Btn_Bio.Visible = true;
                Btn_Cinsiyet.Visible = true;
                Btn_Yas.Visible = true;
                Lbl_Explain.Visible = false;
                pb_Detil.Image = Properties.Resources.Up;
                Pb_UserPhoto.ImageLocation = Lbl_Image.Text.ToString();
                Pb_UserPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                Lbl_Name.Location = new Point(122, 9);
                Pb_UserPhoto.Width = 120;
                pb_Update.Visible = true;
                pb_Delete.Visible = true;
            }
            else
            {
                this.Height = 80;
                Btn_Bio.Visible = false;
                Btn_Cinsiyet.Visible = false;
                Btn_Yas.Visible = false;
                Lbl_Explain.Visible = true;
                pb_Detil.Image = Properties.Resources.Down;
                Pb_UserPhoto.Image = Properties.Resources.User;
                Pb_UserPhoto.SizeMode = PictureBoxSizeMode.CenterImage;
                Lbl_Name.Location = new Point(86, 9);
                Pb_UserPhoto.Width = 80;
                pb_Update.Visible = false;
                pb_Delete.Visible = false;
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
            string sorgu = "DELETE FROM Tbl_Yonetmen WHERE ID=@p1";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", Lbl_Id.Text);
            command.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("YÖNETMEN KAYDI BAŞARILI BİR ŞEKİLDE SİLİNDİ!");
            this.Hide();
        }

        private void pb_Update_Click(object sender, EventArgs e)
        {
            Yonetmen.frmYonetmenDuzenlemeEkrani frm = new Yonetmen.frmYonetmenDuzenlemeEkrani();
            frm.id = Lbl_Id.Text;
            frm.ShowDialog();
        }
    }
}
