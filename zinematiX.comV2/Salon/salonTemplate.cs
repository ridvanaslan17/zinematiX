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
namespace zinematiX.comV2.Salon
{
    public partial class salonTemplate : UserControl
    {
        public salonTemplate()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void pb_Detil_Click(object sender, EventArgs e)
        {
            if (this.Height==40)
            {
                this.Height = 75;
                pb_Update.Visible = true;
                pb_Delete.Visible = true;
                Txt_Name.Visible = true;
                Cb_Chair_Count.Visible = true;
            }
            else
            {
                this.Height = 40;
                pb_Update.Visible = false;
                pb_Delete.Visible = false;
                Txt_Name.Visible = false;
                Cb_Chair_Count.Visible = false;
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
            string sorgu = "DELETE FROM Tbl_Salon WHERE ID=@p1";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", Lbl_Id.Text);
            command.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("SALON KAYDI BAŞARILI BİR ŞEKİLDE SİLİNDİ!");
            this.Hide();
        }

        private void pb_Update_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            string sorgu = "UPDATE Tbl_Salon SET SALONADI=@p1,KOLTUKSAYISI=@p2 WHERE ID=@p3";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", Txt_Name.Text.ToUpper());
            command.Parameters.AddWithValue("@p2", Cb_Chair_Count.Text);
            command.Parameters.AddWithValue("@p3", Lbl_Id.Text);
            command.ExecuteNonQuery();
            baglanti.Close();
            bilgiGetir();
            MessageBox.Show("SALON KAYDI BAŞARILI BİR ŞEKİLDE GÜNCELLENDİ!");
        }
        void bilgiGetir()
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Salon WHERE ID=@p1";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@p1", Lbl_Id.Text);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                Txt_Name.Text = dr["SALONADI"].ToString();
                Cb_Chair_Count.Text = dr["KOLTUKSAYISI"].ToString();
                Lbl_Name.Text = dr["SALONADI"].ToString();
                Lbl_Count.Text = "KOLTUK SAYISI: " + dr["KOLTUKSAYISI"].ToString();
            }
            baglanti.Close();
        }

        private void salonTemplate_Load(object sender, EventArgs e)
        {
            bilgiGetir();
            for (int i = 1; i < 201; i++)
            {
                Cb_Chair_Count.Items.Add(i.ToString());
            }
        }
    }
}
