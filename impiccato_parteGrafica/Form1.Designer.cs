namespace impiccato_parteGrafica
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
            textBoxInserisci = new TextBox();
            titolo = new Label();
            buttonJolly = new Button();
            buttonStart = new Button();
            buttonInserisci = new Button();
            buttonAnimali = new Button();
            buttonPaesi = new Button();
            buttonOggetti = new Button();
            buttonFacile = new Button();
            buttonMedia = new Button();
            buttonDifficile = new Button();
            labelTrattini = new Label();
            SuspendLayout();
            // 
            // textBoxInserisci
            // 
            textBoxInserisci.Location = new Point(55, 270);
            textBoxInserisci.Name = "textBoxInserisci";
            textBoxInserisci.Size = new Size(123, 23);
            textBoxInserisci.TabIndex = 0;
            textBoxInserisci.TextChanged += textBoxInserisci_TextChanged;
            // 
            // titolo
            // 
            titolo.AutoSize = true;
            titolo.BackColor = SystemColors.Control;
            titolo.BorderStyle = BorderStyle.Fixed3D;
            titolo.Font = new Font("Showcard Gothic", 36F, FontStyle.Italic, GraphicsUnit.Point, 0);
            titolo.Location = new Point(121, 9);
            titolo.Name = "titolo";
            titolo.Size = new Size(567, 62);
            titolo.TabIndex = 1;
            titolo.Text = "GIOCO DELL'IMPICCATO";
            titolo.Click += titolo_Click;
            // 
            // buttonJolly
            // 
            buttonJolly.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonJolly.Location = new Point(216, 261);
            buttonJolly.Name = "buttonJolly";
            buttonJolly.Size = new Size(80, 36);
            buttonJolly.TabIndex = 6;
            buttonJolly.Text = "Jolly";
            buttonJolly.UseVisualStyleBackColor = true;
            buttonJolly.Click += buttonJolly_Click;
            // 
            // buttonStart
            // 
            buttonStart.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonStart.Location = new Point(55, 146);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(123, 36);
            buttonStart.TabIndex = 7;
            buttonStart.Text = "Genera parola";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonInserisci
            // 
            buttonInserisci.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonInserisci.Location = new Point(55, 237);
            buttonInserisci.Name = "buttonInserisci";
            buttonInserisci.Size = new Size(123, 27);
            buttonInserisci.TabIndex = 8;
            buttonInserisci.Text = "Inserisci lettera";
            buttonInserisci.UseVisualStyleBackColor = true;
            buttonInserisci.Click += buttonInserisci_Click;
            // 
            // buttonAnimali
            // 
            buttonAnimali.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonAnimali.Location = new Point(121, 217);
            buttonAnimali.Name = "buttonAnimali";
            buttonAnimali.Size = new Size(141, 47);
            buttonAnimali.TabIndex = 9;
            buttonAnimali.Text = "Animali";
            buttonAnimali.UseVisualStyleBackColor = true;
            buttonAnimali.Click += buttonAnimali_Click;
            // 
            // buttonPaesi
            // 
            buttonPaesi.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonPaesi.Location = new Point(491, 217);
            buttonPaesi.Name = "buttonPaesi";
            buttonPaesi.Size = new Size(141, 47);
            buttonPaesi.TabIndex = 10;
            buttonPaesi.Text = "Paesi";
            buttonPaesi.UseVisualStyleBackColor = true;
            buttonPaesi.Click += buttonPaesi_Click;
            // 
            // buttonOggetti
            // 
            buttonOggetti.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonOggetti.Location = new Point(297, 217);
            buttonOggetti.Name = "buttonOggetti";
            buttonOggetti.Size = new Size(141, 47);
            buttonOggetti.TabIndex = 11;
            buttonOggetti.Text = "Oggetti";
            buttonOggetti.UseVisualStyleBackColor = true;
            buttonOggetti.Click += buttonOggetti_Click;
            // 
            // buttonFacile
            // 
            buttonFacile.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonFacile.Location = new Point(302, 141);
            buttonFacile.Name = "buttonFacile";
            buttonFacile.Size = new Size(141, 47);
            buttonFacile.TabIndex = 12;
            buttonFacile.Text = "Facile";
            buttonFacile.UseVisualStyleBackColor = true;
            buttonFacile.Click += buttonFacile_Click;
            // 
            // buttonMedia
            // 
            buttonMedia.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonMedia.Location = new Point(302, 217);
            buttonMedia.Name = "buttonMedia";
            buttonMedia.Size = new Size(141, 47);
            buttonMedia.TabIndex = 13;
            buttonMedia.Text = "Media";
            buttonMedia.UseVisualStyleBackColor = true;
            buttonMedia.Click += buttonMedia_Click;
            // 
            // buttonDifficile
            // 
            buttonDifficile.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDifficile.Location = new Point(302, 289);
            buttonDifficile.Name = "buttonDifficile";
            buttonDifficile.Size = new Size(141, 47);
            buttonDifficile.TabIndex = 14;
            buttonDifficile.Text = "Difficile";
            buttonDifficile.UseVisualStyleBackColor = true;
            buttonDifficile.Click += buttonDifficile_Click;
            // 
            // labelTrattini
            // 
            labelTrattini.AutoSize = true;
            labelTrattini.Location = new Point(258, 167);
            labelTrattini.Name = "labelTrattini";
            labelTrattini.Size = new Size(42, 15);
            labelTrattini.TabIndex = 15;
            labelTrattini.Text = "trattini";
            labelTrattini.Click += labelTrattini_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelTrattini);
            Controls.Add(buttonDifficile);
            Controls.Add(buttonMedia);
            Controls.Add(buttonFacile);
            Controls.Add(buttonOggetti);
            Controls.Add(buttonPaesi);
            Controls.Add(buttonAnimali);
            Controls.Add(buttonInserisci);
            Controls.Add(buttonStart);
            Controls.Add(buttonJolly);
            Controls.Add(titolo);
            Controls.Add(textBoxInserisci);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxInserisci;
        private Label titolo;
        private Label inserisci;
        private Button buttonJolly;
        private Button buttonStart;
        private Button buttonInserisci;
        private Button buttonAnimali;
        private Button buttonPaesi;
        private Button buttonOggetti;
        private Button buttonFacile;
        private Button buttonMedia;
        private Button buttonDifficile;
        private Label labelTrattini;
    }
}
