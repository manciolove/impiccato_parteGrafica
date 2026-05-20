using System.Windows.Forms;
namespace impiccato_parteGrafica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int tentativi = 0;
        string parola = "";
        string trattini = "";
        int jolly = 0; 
        Random rnd = new Random();

        string[] animali = new string[100];
        string[] oggetti = new string[100];
        string[] paesi = new string[100];

        int contAn = 0, contOg = 0, contPa = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            Visualizzazione(1);

            using(StreamReader sr = new StreamReader("impiccato.csv"))
            { 

                sr.ReadLine();
                string riga = sr.ReadLine();

                while (riga != null)
                {
                    string[] array = riga.Split(',');

                    animali[contAn] = array[0];
                    contAn++;

                    oggetti[contOg] = array[1];
                    contOg++;

                    paesi[contPa] = array[2];
                    contPa++;

                    riga = sr.ReadLine();
                }
                sr.ReadLine();
            }
        }



        // button facile
        private void buttonFacile_Click(object sender, EventArgs e)
        {
            tentativi = 10;
            Visualizzazione(2);
        }

        // button medio
        private void buttonMedia_Click(object sender, EventArgs e)
        {
            tentativi = 7;
            Visualizzazione(2);
        }

        // button difficile
        private void buttonDifficile_Click(object sender, EventArgs e)
        {
            tentativi = 5;
            Visualizzazione(2);
        }



        // button animali
        private void buttonAnimali_Click(object sender, EventArgs e)
        {
            int i = rnd.Next(0, contAn);
            parola = animali[i];
            IniziaGioco();
        }

        // button oggetti
        private void buttonOggetti_Click(object sender, EventArgs e)
        {
            int i = rnd.Next(0, contOg);
            parola = oggetti[i];                   
            IniziaGioco();
        }

        // button paesi 
        private void buttonPaesi_Click(object sender, EventArgs e)
        {
            int i = rnd.Next(0, contPa);
            parola = paesi[i];
            IniziaGioco();
        }



        // inizio gioco
        private void IniziaGioco()
        {
            trattini = "";
            for (int i = 0; i < parola.Length; i++)
            {
                trattini = trattini + "-";
            }
            labelTrattini.Text = trattini;
            Visualizzazione(3);
        }


        // button genera parola
        private void buttonStart_Click(object sender, EventArgs e)
        {

        }


        // button inserisci parola
        private void buttonInserisci_Click(object sender, EventArgs e)
        {
            string letteraStringa = textBoxInserisci.Text;
            char lettera = letteraStringa[0];
            textBoxInserisci.Text = "";

            bool trovata = false;
            string nuovoTrattini = "";

            
            for (int i = 0; i < parola.Length; i++)
            {
                if (parola[i] == lettera)
                {
                    nuovoTrattini = nuovoTrattini + lettera; 
                    trovata = true;
                }
                else
                {
                    nuovoTrattini = nuovoTrattini + trattini[i]; 
                }
            }

            trattini = nuovoTrattini;
            labelTrattini.Text = trattini;

           
            if (trovata == false)
            {
                tentativi = tentativi - 1;
                MessageBox.Show("lettera sbagliata, tentativi rimasti: " + tentativi);
            }

           
            VerificaFineGioco();
        }


        // button jolly
        private void buttonJolly_Click(object sender, EventArgs e)
        {
            if (jolly == 1)
            {
                MessageBox.Show("hai già usato il jolly");
                return;
            }

            string nuovoTrattini = "";
            bool jollyApplicato = false;

            for (int i = 0; i < parola.Length; i++)
            {
               
                if (trattini[i] == '-' && jollyApplicato == false)
                {
                    nuovoTrattini = nuovoTrattini + parola[i];
                    jollyApplicato = true;
                }
                else
                {
                    nuovoTrattini = nuovoTrattini + trattini[i]; 
                }
            }

            trattini = nuovoTrattini;
            labelTrattini.Text = trattini;
            jolly = 1; 
            MessageBox.Show("jolly usato");

            VerificaFineGioco();
        }


        private void VerificaFineGioco()
        {
           
            bool vittoria = true;
            for (int i = 0; i < trattini.Length; i++)
            {
                if (trattini[i] == '-')
                {
                    vittoria = false; 
                }
            }

            if (vittoria == true)
            {
                MessageBox.Show("hai vinto, parola: " + parola);
                ResetGioco();
            }
           
            else if (tentativi <= 0)
            {
                MessageBox.Show("hai perso, parola: " + parola);
                ResetGioco();
            }
        }

        private void ResetGioco()
        {
            jolly = 0;     
            Visualizzazione(1); 
        }


        // visualizzazione schermata e button
        private void Visualizzazione(int v = 1)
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
                textBoxInserisci.Visible = false; 
                labelTrattini.Visible = false;
            }
            if (v == 2)
            {
                buttonFacile.Visible = false; 
                buttonMedia.Visible = false; 
                buttonDifficile.Visible = false;

                buttonAnimali.Visible = true;
                buttonOggetti.Visible = true;
                buttonPaesi.Visible = true;

                buttonJolly.Visible = false;
                buttonInserisci.Visible = false;
                textBoxInserisci.Visible = false; 
                labelTrattini.Visible = false;
            }
            if (v == 3)
            {
                buttonFacile.Visible = false;
                buttonMedia.Visible = false;
                buttonDifficile.Visible = false;

                buttonAnimali.Visible = false;
                buttonOggetti.Visible = false;
                buttonPaesi.Visible = false;

                buttonJolly.Visible = true;
                buttonInserisci.Visible = true;
                textBoxInserisci.Visible = true;
                labelTrattini.Visible = true;
            }
        }

        // text box inserisci 
        private void textBoxInserisci_TextChanged(object sender, EventArgs e)
        { 

        }


        private void titolo_Click(object sender, EventArgs e) 
        { 
        
        }
        private void labelTrattini_Click(object sender, EventArgs e) 
        {
        
        }

    }
}