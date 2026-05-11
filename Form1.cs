using Classe_orario;

namespace COrarioForm
{
    public partial class Form1 : Form
    {
        COrario orario = new COrario();
        public Form1()
        {
            InitializeComponent();
        }

        private void Imposta_Click(object sender, EventArgs e)
        {
            orario = new COrario(
                int.Parse(textBox1.Text),
                int.Parse(textBox2.Text),
                int.Parse(textBox3.Text)
                );

            label1.Text = orario.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "00, 00, 00";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            orario.Aggiungi(1);
            label1.Text = orario.ToString(); // Senza questa riga, la Label non saprà mai che l'orario è cambiato
        }


    }
}
