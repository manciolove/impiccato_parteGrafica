using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
namespace impiccato_parteGrafica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }


        // variabili globali
        int tentativi = 0;
        string trattini = "";
        Random rnd = new Random();



        // button start
        private void buttonStart_Click(object sender, EventArgs e)
        {
            List<string> animali = new List<string>();
            List<string> oggetti = new List<string>();
            List<string> paesi = new List<string>();

            string[] array;

            using (StreamReader sr = new StreamReader("impiccato.csv"))
            {
                sr.ReadLine();
                string riga = sr.ReadLine();
                while (riga != null)
                {
                    array = riga.Split(',');

                    for (int i = 0; i < array.Length; i++)
                    {
                        animali.Add(array[0]);
                        oggetti.Add(array[1]);
                        paesi.Add(array[2]);
                    }
                    for (int i = 0; i < animali.Count; i++)
                    {
                        trattini += "-";
                        labelTrattini.Text = "";
                        labelTrattini.Text = trattini;
                    }
                    
                    sr.ReadLine();
                }
            }
        }


        // button jolly
        private void buttonJolly_Click(object sender, EventArgs e)
        {
            Visualizzazione(3);
        }


        // button inserisci lettera
        private void buttonInserisci_Click(object sender, EventArgs e)
        {
            Visualizzazione(3);

        }


        // text box inserisci lettera
        private void textBoxInserisci_TextChanged(object sender, EventArgs e)
        {
            Visualizzazione(3);
        }


        // label titolo
        private void titolo_Click(object sender, EventArgs e)
        {

        }


        // button categoria animale
        private void buttonAnimali_Click(object sender, EventArgs e)
        {
            Visualizzazione(2);

        }


        // button categoria oggetti
        private void buttonOggetti_Click(object sender, EventArgs e)
        {
            Visualizzazione(2);
        }


        // button categoria paesi
        private void buttonPaesi_Click(object sender, EventArgs e)
        {
            Visualizzazione(2);
        }


        // scelta schermata
        

        // visualizzazione
        private void Visualizzazione(int v)
        {
            if (v == 1)
            {
                buttonFacile.Visible = true;
                buttonMedia.Visible = true;
                buttonDifficile.Visible = true;

                buttonAnimali.Visible = false;
                buttonOggetti.Visible = false;
                buttonPaesi.Visible = false;

                buttonJolly.Visible = false;
                buttonInserisci.Visible = false;
                buttonStart.Visible = false;
                textBoxInserisci.Visible = false;
                labelTrattini.Visible = false;
            }
            else if (v == 2) 
            {
                buttonFacile.Visible = false;
                buttonMedia.Visible = false;
                buttonDifficile.Visible = false;

                buttonAnimali.Visible = true;
                buttonOggetti.Visible = true;
                buttonPaesi.Visible = true;

                buttonJolly.Visible = false;
                buttonInserisci.Visible = false;
                buttonStart.Visible = false;
                textBoxInserisci.Visible = false;
                labelTrattini.Visible = false;
            }
            else if (v == 3)
            {
                buttonFacile.Visible = false;
                buttonMedia.Visible = false;
                buttonDifficile.Visible = false;

                buttonAnimali.Visible = false;
                buttonOggetti.Visible = false;
                buttonPaesi.Visible = false;

                buttonJolly.Visible = true;
                buttonInserisci.Visible = true;
                buttonStart.Visible = true;
                textBoxInserisci.Visible = true;
                labelTrattini.Visible = true;
            }
            
        }

        


        // button difficolta facile
        private void buttonFacile_Click(object sender, EventArgs e)
        {
            tentativi = 10;
            Visualizzazione(1);

        }

        // button difficolta media
        private void buttonMedia_Click(object sender, EventArgs e)
        {
            tentativi = 7;
            Visualizzazione(1);

        }

        // button difficolta difficile
        private void buttonDifficile_Click(object sender, EventArgs e)
        {
            tentativi = 5;
            Visualizzazione(1);
        
        }

        private void labelTrattini_Click(object sender, EventArgs e)
        {

        }
    }
}
