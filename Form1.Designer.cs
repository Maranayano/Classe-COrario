namespace COrario_Form
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Imposta = new Button();
            Ore = new TextBox();
            Minuti = new TextBox();
            Secondi = new TextBox();
            Orario_Finale = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            Azzera = new Button();
            Ore2 = new TextBox();
            Minuti2 = new TextBox();
            Secondi2 = new TextBox();
            Somma = new Button();
            Sottrazione = new Button();
            Prodotto = new Button();
            Risultato = new Label();
            Intero1 = new TextBox();
            Maggiore = new Button();
            SuspendLayout();
            // 
            // Imposta
            // 
            Imposta.Location = new Point(352, 193);
            Imposta.Name = "Imposta";
            Imposta.Size = new Size(94, 29);
            Imposta.TabIndex = 0;
            Imposta.Text = "Imposta";
            Imposta.UseVisualStyleBackColor = true;
            Imposta.Click += Imposta_Click;
            // 
            // Ore
            // 
            Ore.Location = new Point(102, 126);
            Ore.Name = "Ore";
            Ore.Size = new Size(105, 27);
            Ore.TabIndex = 1;
            // 
            // Minuti
            // 
            Minuti.Location = new Point(332, 126);
            Minuti.Name = "Minuti";
            Minuti.Size = new Size(128, 27);
            Minuti.TabIndex = 2;
            // 
            // Secondi
            // 
            Secondi.Location = new Point(595, 126);
            Secondi.Name = "Secondi";
            Secondi.Size = new Size(135, 27);
            Secondi.TabIndex = 3;
            // 
            // Orario_Finale
            // 
            Orario_Finale.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Orario_Finale.Location = new Point(152, 7);
            Orario_Finale.Name = "Orario_Finale";
            Orario_Finale.Size = new Size(500, 100);
            Orario_Finale.TabIndex = 4;
            Orario_Finale.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Azzera
            // 
            Azzera.Location = new Point(152, 193);
            Azzera.Name = "Azzera";
            Azzera.Size = new Size(94, 29);
            Azzera.TabIndex = 5;
            Azzera.Text = "Azzera";
            Azzera.UseVisualStyleBackColor = true;
            Azzera.Click += Azzera_Click;
            // 
            // Ore2
            // 
            Ore2.Location = new Point(102, 261);
            Ore2.Name = "Ore2";
            Ore2.Size = new Size(105, 27);
            Ore2.TabIndex = 6;
            // 
            // Minuti2
            // 
            Minuti2.Location = new Point(332, 261);
            Minuti2.Name = "Minuti2";
            Minuti2.Size = new Size(128, 27);
            Minuti2.TabIndex = 7;
            // 
            // Secondi2
            // 
            Secondi2.Location = new Point(595, 261);
            Secondi2.Name = "Secondi2";
            Secondi2.Size = new Size(135, 27);
            Secondi2.TabIndex = 8;
            // 
            // Somma
            // 
            Somma.Location = new Point(102, 337);
            Somma.Name = "Somma";
            Somma.Size = new Size(94, 29);
            Somma.TabIndex = 9;
            Somma.Text = "+";
            Somma.UseVisualStyleBackColor = true;
            Somma.Click += Somma_Click;
            // 
            // Sottrazione
            // 
            Sottrazione.Location = new Point(352, 337);
            Sottrazione.Name = "Sottrazione";
            Sottrazione.Size = new Size(94, 29);
            Sottrazione.TabIndex = 10;
            Sottrazione.Text = "-";
            Sottrazione.UseVisualStyleBackColor = true;
            // 
            // Prodotto
            // 
            Prodotto.Location = new Point(617, 337);
            Prodotto.Name = "Prodotto";
            Prodotto.Size = new Size(94, 29);
            Prodotto.TabIndex = 11;
            Prodotto.Text = "*";
            Prodotto.UseVisualStyleBackColor = true;
            // 
            // Risultato
            // 
            Risultato.Location = new Point(102, 391);
            Risultato.Name = "Risultato";
            Risultato.Size = new Size(500, 50);
            Risultato.TabIndex = 12;
            // 
            // Intero1
            // 
            Intero1.Location = new Point(641, 391);
            Intero1.Name = "Intero1";
            Intero1.Size = new Size(135, 27);
            Intero1.TabIndex = 13;
            // 
            // Maggiore
            // 
            Maggiore.Location = new Point(482, 337);
            Maggiore.Name = "Maggiore";
            Maggiore.Size = new Size(94, 29);
            Maggiore.TabIndex = 14;
            Maggiore.Text = "Maggiore";
            Maggiore.UseVisualStyleBackColor = true;
            Maggiore.Click += Maggiore_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Maggiore);
            Controls.Add(Intero1);
            Controls.Add(Risultato);
            Controls.Add(Prodotto);
            Controls.Add(Sottrazione);
            Controls.Add(Somma);
            Controls.Add(Secondi2);
            Controls.Add(Minuti2);
            Controls.Add(Ore2);
            Controls.Add(Azzera);
            Controls.Add(Orario_Finale);
            Controls.Add(Secondi);
            Controls.Add(Minuti);
            Controls.Add(Ore);
            Controls.Add(Imposta);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Imposta;
        private TextBox Ore;
        private TextBox Minuti;
        private TextBox Secondi;
        private Label Orario_Finale;
        private System.Windows.Forms.Timer timer1;
        private Button Azzera;
        private TextBox Ore2;
        private TextBox Minuti2;
        private TextBox Secondi2;
        private Button Somma;
        private Button Sottrazione;
        private Button Prodotto;
        private Label Risultato;
        private TextBox Intero1;
        private Button Maggiore;
    }
}
