using COrario_Form.Classe_orario;

namespace COrario_Form
{
    public partial class Form1 : Form
    {
        // false = Modifica OraSistema, true = Modifica ora inserita
        bool bottone = false;
        public COrario ora2 = new COrario();
        public COrario OraSistema = new COrario(DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
        public COrario ora = new COrario();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Orario_Finale.Text = OraSistema.ToString();
            timer1.Interval = 1000;
            timer1.Start(); // Facciamo partire il timer subito per vedere l'ora scorrere
        }

        private void Imposta_Click(object sender, EventArgs e)
        {
            // Gestione dei valori di input con TryParse per evitare crash se i campi sono vuoti

            // Invertiamo lo stato del bottone ad ogni click
            bottone = !bottone;

            if (bottone == true)
            {
                ora.ore = Int32.Parse(Ore.Text);
                ora.minuti = Int32.Parse(Minuti.Text);
                ora.secondi = Int32.Parse(Secondi.Text);
                ora.Normalizza(); // Normalizziamo subito l'input
                Orario_Finale.Text = ora.ToString();
            }
            else
            {
                OraSistema.Normalizza(); // Normalizziamo subito l'input
                Orario_Finale.Text = OraSistema.ToString();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Entrambi gli orari scorrono in background
            OraSistema.secondi++;
            OraSistema.Normalizza();

            ora.secondi++;
            ora.Normalizza();

            // Mostriamo sul Form solo quello selezionato dal "bottone"
            if (bottone)
            {
                Orario_Finale.Text = ora.ToString();
            }
            else
            {
                Orario_Finale.Text = OraSistema.ToString();
            }
        }

        private void Azzera_Click(object sender, EventArgs e)
        {
            ora.ore = 0;
            ora.minuti = 0;
            ora.secondi = 0;
            Orario_Finale.Text = ora.ToString();
        }

        private void Somma_Click(object sender, EventArgs e)
        {
            ora2.ore = Int32.Parse(Ore2.Text);
            ora2.minuti = Int32.Parse(Minuti2.Text);
            ora2.secondi = Int32.Parse(Secondi2.Text);
            Risultato.Text = (ora + ora2).ToString();
        }
        private void Sottrazione_Click(object sender, EventArgs e)
        {
            ora2.ore = Int32.Parse(Ore2.Text);
            ora2.minuti = Int32.Parse(Minuti2.Text);
            ora2.secondi = Int32.Parse(Secondi2.Text);
            Risultato.Text = (ora - ora2).ToString();
        }
        private void Prodotto_Click(object sender, EventArgs e)
        {
            int num = Int32.Parse(Intero1.Text);
            ora2.ore = Int32.Parse(Ore2.Text);
            ora2.minuti = Int32.Parse(Minuti2.Text);
            ora2.secondi = Int32.Parse(Secondi2.Text);
            Risultato.Text = (ora * num).ToString();
        }

        private void Maggiore_Click(object sender, EventArgs e)
        {
            ora2.ore = Int32.Parse(Ore2.Text);
            ora2.minuti = Int32.Parse(Minuti2.Text);
            ora2.secondi = Int32.Parse(Secondi2.Text);
            Risultato.Text = (ora >> ora2).ToString();
        }
    }
}