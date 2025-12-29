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
    public partial class filmYonetmenListesiTemplate : UserControl
    {
        public filmYonetmenListesiTemplate()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=zinematiX.comDB;Integrated Security=True");
        private void Pb_Select_Click(object sender, EventArgs e)
        {
            
        }

        private void Btn_Name_Click(object sender, EventArgs e)
        {
            if (Pb_Select.BackColor == Color.FromArgb(73, 110, 125))
            {
                Pb_Select.BackColor = Color.FromArgb(2, 166, 118);
                Btn_Name.ForeColor = Color.FromArgb(2, 166, 118);
                kayitEkle();
            }
            else
            {
                Pb_Select.BackColor = Color.FromArgb(73, 110, 125);
                Btn_Name.ForeColor = Color.FromArgb(73, 110, 125);
                kayitCikar();
            }
        }

        void kayitEkle()
        {
            baglanti.Open();
            string sorgu = "INSERT INTO Tbl_Gecici (ID,ADSOYAD,KATEGORI) VALUES (@ID,@ADSOYAD,@KATEGORI)";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@ID", Lbl_ID.Text);
            command.Parameters.AddWithValue("@ADSOYAD",Btn_Name.Text);
            command.Parameters.AddWithValue("@KATEGORI","2");
            command.ExecuteNonQuery();
            baglanti.Close();
        }
        void kayitCikar()
        {
            baglanti.Open();
            string sorgu = "DELETE FROM Tbl_Gecici WHERE ID=@ID";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@ID", Lbl_ID.Text);
            command.ExecuteNonQuery();
            baglanti.Close();
        }
        void kayitKontrol()
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Gecici WHERE ID=@ID AND KATEGORI=@KATEGORI";
            SqlCommand command = new SqlCommand(sorgu, baglanti);
            command.Parameters.AddWithValue("@ID", Lbl_ID.Text);
            command.Parameters.AddWithValue("@KATEGORI", "2");
            SqlDataReader DR = command.ExecuteReader();
            if (DR.Read())
            {
                Pb_Select.BackColor = Color.FromArgb(2, 166, 118);
                Btn_Name.ForeColor = Color.FromArgb(2, 166, 118);
            }
            else
            {
                Pb_Select.BackColor = Color.FromArgb(73, 110, 125);
                Btn_Name.ForeColor = Color.FromArgb(73, 110, 125);
            }
            baglanti.Close();
        }
        private void filmYonetmenListesiTemplate_Load(object sender, EventArgs e)
        {
            kayitKontrol();
        }
    }
}
