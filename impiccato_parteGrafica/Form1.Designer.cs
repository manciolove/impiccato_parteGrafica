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
            textBoxRis = new TextBox();
            inserisci = new Label();
            buttonJolly = new Button();
            SuspendLayout();
            // 
            // textBoxInserisci
            // 
            textBoxInserisci.Location = new Point(74, 270);
            textBoxInserisci.Name = "textBoxInserisci";
            textBoxInserisci.Size = new Size(98, 23);
            textBoxInserisci.TabIndex = 0;
            textBoxInserisci.TextChanged += textBox1_TextChanged_1;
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
            titolo.Click += label1_Click;
            // 
            // textBoxRis
            // 
            textBoxRis.Location = new Point(65, 165);
            textBoxRis.Name = "textBoxRis";
            textBoxRis.Size = new Size(359, 23);
            textBoxRis.TabIndex = 2;
            // 
            // inserisci
            // 
            inserisci.AutoSize = true;
            inserisci.BorderStyle = BorderStyle.Fixed3D;
            inserisci.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inserisci.Location = new Point(74, 240);
            inserisci.Name = "inserisci";
            inserisci.Size = new Size(98, 19);
            inserisci.TabIndex = 3;
            inserisci.Text = "inserisci lettera";
            inserisci.Click += inserisci_Click;
            // 
            // buttonJolly
            // 
            buttonJolly.Location = new Point(248, 270);
            buttonJolly.Name = "buttonJolly";
            buttonJolly.Size = new Size(80, 23);
            buttonJolly.TabIndex = 6;
            buttonJolly.Text = "Jolly";
            buttonJolly.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonJolly);
            Controls.Add(inserisci);
            Controls.Add(textBoxRis);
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
        private TextBox textBoxRis;
        private Label inserisci;
        private Button buttonJolly;
    }
}
