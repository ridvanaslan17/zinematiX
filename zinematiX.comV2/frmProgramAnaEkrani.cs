using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zinematiX.comV2
{
    public partial class frmProgramAnaEkrani : Form
    {
        public frmProgramAnaEkrani()
        {
            InitializeComponent();
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void frmProgramAnaEkrani_Load(object sender, EventArgs e)
        {
            
        }

        private void Btn_Yonetmen_Kayit_Click(object sender, EventArgs e)
        {
            Yonetmen.frmYonetmenKayitEkrani frm = new Yonetmen.frmYonetmenKayitEkrani();
            frm.ShowDialog();
        }

        private void Btn_Yonetmen_Liste_Click(object sender, EventArgs e)
        {
            Yonetmen.frmYonetmenListeEkrani frm = new Yonetmen.frmYonetmenListeEkrani();
            frm.ShowDialog();
        }

        private void Btn_Oyuncu_Kayit_Click(object sender, EventArgs e)
        {
            Oyuncu.frmOyuncuKayitEkrani frm = new Oyuncu.frmOyuncuKayitEkrani();
            frm.ShowDialog();
        }

        private void Btn_Oyuncu_Liste_Click(object sender, EventArgs e)
        {
            Oyuncu.frmOyuncuListeEkrani frm = new Oyuncu.frmOyuncuListeEkrani();
            frm.ShowDialog();
        }

        private void Btn_Salon_Islemleri_Click(object sender, EventArgs e)
        {
            Salon.frmSalonIslemEkrani frm = new Salon.frmSalonIslemEkrani();
            frm.ShowDialog();
        }

        private void Btn_Film_Kayit_Click(object sender, EventArgs e)
        {
            Film.frmFilmKayitEkrani frm = new Film.frmFilmKayitEkrani();
            frm.ShowDialog();
        }

        private void Btn_Film_Liste_Click(object sender, EventArgs e)
        {
            Film.frmFilmListeEkrani frm = new Film.frmFilmListeEkrani();
            frm.ShowDialog();
        }
    }
}
