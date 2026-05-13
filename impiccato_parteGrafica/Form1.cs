using System.Windows.Forms;
namespace impiccato_parteGrafica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        // scelta categoria
        int sceltaCat = 0;
        Random rnd = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        // button jolly
        private void buttonJolly_Click(object sender, EventArgs e)
        {

        }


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
                   
                    if (sceltaCat == 1)
                    {
                       rnd.Next(0, animali.Count);
                    }
                    else if (sceltaCat == 2)
                    {
                        rnd.Next(0, oggetti.Count);
                    }
                    else if (sceltaCat == 3)
                    {
                        rnd.Next(0, paesi.Count);
                    }

                        sr.ReadLine();
                }
            }
        }


        // button inserisci lettera
        private void buttonInserisci_Click(object sender, EventArgs e)
        {

        }


        // text box inserisci lettera
        private void textBoxInserisci_TextChanged(object sender, EventArgs e)
        {

        }


        // label titolo
        private void titolo_Click(object sender, EventArgs e)
        {

        }


        // button categoria animale
        private void buttonAnimali_Click(object sender, EventArgs e)
        {

        }


        // button categoria oggetti
        private void buttonOggetti_Click(object sender, EventArgs e)
        {

        }


        // button categoria paesi
        private void buttonPaesi_Click(object sender, EventArgs e)
        {

        }
    }
}
