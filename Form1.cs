using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Joc_21

{
    public partial class Form1 : Form
    {
        private Pachet pachet;
        private Mana manaJucator;
        private Mana manaDealer;
        private List<PictureBox> imaginiCartiPeEcran = new List<PictureBox>();
                                                                              
                                                                              

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            pachet = new Pachet();
            pachet.Amesteca();

            manaJucator = new Mana();
            manaDealer = new Mana();

            manaJucator.AdaugaCarte(pachet.ImparteCarte());
            manaDealer.AdaugaCarte(pachet.ImparteCarte());
            manaJucator.AdaugaCarte(pachet.ImparteCarte());
            manaDealer.AdaugaCarte(pachet.ImparteCarte());

            btnTrage.Enabled = true;
            btnStai.Enabled = true;

            ActualizeazaAfisaj();
        }

        private void btnTrage_Click(object sender, EventArgs e)
        {
            manaJucator.AdaugaCarte(pachet.ImparteCarte());
            ActualizeazaAfisaj();

            if (manaJucator.CalculeazaPunctaj() > 21)
            {
                MessageBox.Show("Ai depășit 21! Ai pierdut!");
                ResetJoc();
            }
            
        }

        private void btnStai_Click(object sender, EventArgs e)
        {
            while (manaDealer.CalculeazaPunctaj() < 17)
            {
                manaDealer.AdaugaCarte(pachet.ImparteCarte());
            }

            ActualizeazaAfisaj();
            VerificaCastigator();
        }

        private void ActualizeazaAfisaj()
        {
            
            foreach (var poza in imaginiCartiPeEcran)
            {
                this.Controls.Remove(poza);
                poza.Dispose();
            }
            imaginiCartiPeEcran.Clear(); 

            
            if (lblJucator != null) lblJucator.Text = "Scor Jucător: " + manaJucator.CalculeazaPunctaj();
            if (lblDealer != null) lblDealer.Text = "Scor Dealer: " + manaDealer.CalculeazaPunctaj();

            
            AfiseazaCartiGrafic(manaDealer.Carti, 30, 50);
            AfiseazaCartiGrafic(manaJucator.Carti, 30, 300);
        }

        private void AfiseazaCartiGrafic(List<Carte> listaCarti, int xStart, int yStart)
     
        {
            int x = xStart;

            foreach (Carte c in listaCarti)
            {
                PictureBox pb = new PictureBox();
                pb.Width = 100;
                pb.Height = 145;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Location = new Point(x, yStart);

                
                string numeFisier = "Imagini\\" + c.Valoare.ToString() + "_de_" + c.Culoare.ToString() + ".png";
                string caleCompleta = Path.Combine(Application.StartupPath, numeFisier);

                if (File.Exists(caleCompleta))
                {
                    pb.Image = Image.FromFile(caleCompleta);
                    pb.BackColor = Color.Transparent;
                }
                else
                {
                    pb.BackColor = Color.Red;
                   
                }

                this.Controls.Add(pb);
                pb.BringToFront();
                imaginiCartiPeEcran.Add(pb);

                x += 110;
            }
        }

        private void VerificaCastigator()
       
        {
            int scorJucator = manaJucator.CalculeazaPunctaj();
            int scorDealer = manaDealer.CalculeazaPunctaj();

            if (scorDealer > 21) MessageBox.Show("Dealerul a depășit! Ai câștigat!");
            else if (scorDealer > scorJucator) MessageBox.Show("Dealerul câștigă!");
            else if (scorJucator > scorDealer) MessageBox.Show("Ai câștigat!");
            else MessageBox.Show("Egalitate!");

            ResetJoc();
        }

        private void ResetJoc()
        {
            btnTrage.Enabled = false;
            btnStai.Enabled = false;
        }
    }
}