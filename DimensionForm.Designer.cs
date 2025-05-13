namespace ProjetCuisine
{
    partial class DimensionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numLargeur = new NumericUpDown();
            numHauteur = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            btnValider = new Button();
            ((System.ComponentModel.ISupportInitialize)numLargeur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHauteur).BeginInit();
            SuspendLayout();
            // 
            // numLargeur
            // 
            numLargeur.Location = new Point(382, 143);
            numLargeur.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numLargeur.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLargeur.Name = "numLargeur";
            numLargeur.Size = new Size(120, 23);
            numLargeur.TabIndex = 0;
            numLargeur.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // numHauteur
            // 
            numHauteur.Location = new Point(382, 188);
            numHauteur.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numHauteur.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHauteur.Name = "numHauteur";
            numHauteur.Size = new Size(120, 23);
            numHauteur.TabIndex = 1;
            numHauteur.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(299, 145);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 2;
            label1.Text = "Largeur (m) :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(296, 190);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 3;
            label2.Text = "Hauteur (m) :";
            label2.Click += label2_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(352, 262);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 4;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // DimensionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnValider);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numHauteur);
            Controls.Add(numLargeur);
            Name = "DimensionForm";
            Text = "DimensionForm";
            ((System.ComponentModel.ISupportInitialize)numLargeur).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHauteur).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numLargeur;
        private NumericUpDown numHauteur;
        private Label label1;
        private Label label2;
        private Button btnValider;
    }
}