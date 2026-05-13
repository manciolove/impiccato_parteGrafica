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
            SuspendLayout();
            // 
            // textBoxInserisci
            // 
            textBoxInserisci.Location = new Point(337, 270);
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
            buttonJolly.Location = new Point(575, 257);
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
            buttonStart.Location = new Point(557, 140);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(131, 36);
            buttonStart.TabIndex = 7;
            buttonStart.Text = "Inizia";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonInserisci
            // 
            buttonInserisci.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonInserisci.Location = new Point(337, 237);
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
            buttonAnimali.Location = new Point(110, 353);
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
            buttonPaesi.Location = new Point(542, 353);
            buttonPaesi.Name = "buttonPaesi";
            buttonPaesi.Size = new Size(128, 47);
            buttonPaesi.TabIndex = 10;
            buttonPaesi.Text = "Paesi";
            buttonPaesi.UseVisualStyleBackColor = true;
            buttonPaesi.Click += buttonPaesi_Click;
            // 
            // buttonOggetti
            // 
            buttonOggetti.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonOggetti.Location = new Point(324, 353);
            buttonOggetti.Name = "buttonOggetti";
            buttonOggetti.Size = new Size(136, 47);
            buttonOggetti.TabIndex = 11;
            buttonOggetti.Text = "Oggetti";
            buttonOggetti.UseVisualStyleBackColor = true;
            buttonOggetti.Click += buttonOggetti_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}
