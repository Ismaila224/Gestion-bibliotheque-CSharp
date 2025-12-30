namespace Gestion_bibliotheque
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
            groupBox1 = new GroupBox();
            label6 = new Label();
            btnRendre = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnSelectionner = new Button();
            btnAjouter = new Button();
            txtAuteur = new TextBox();
            label3 = new Label();
            txtTitre = new TextBox();
            label2 = new Label();
            btnEmprunter = new Button();
            label1 = new Label();
            dgvListe = new DataGridView();
            cbbAffichage = new ComboBox();
            label4 = new Label();
            groupBox2 = new GroupBox();
            txtNomEmprunteur = new TextBox();
            label5 = new Label();
            btnQuitter = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListe).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnRendre);
            groupBox1.Controls.Add(btnSupprimer);
            groupBox1.Controls.Add(btnModifier);
            groupBox1.Controls.Add(btnSelectionner);
            groupBox1.Controls.Add(btnAjouter);
            groupBox1.Controls.Add(txtAuteur);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTitre);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(275, 433);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(94, 23);
            label6.Name = "label6";
            label6.Size = new Size(91, 20);
            label6.TabIndex = 5;
            label6.Text = "Gestion livre";
            // 
            // btnRendre
            // 
            btnRendre.Location = new Point(19, 380);
            btnRendre.Name = "btnRendre";
            btnRendre.Size = new Size(238, 29);
            btnRendre.TabIndex = 9;
            btnRendre.Text = "Rendre";
            btnRendre.UseVisualStyleBackColor = true;
            btnRendre.Click += btnRendre_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(18, 336);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(238, 29);
            btnSupprimer.TabIndex = 8;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(17, 287);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(238, 29);
            btnModifier.TabIndex = 7;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSelectionner
            // 
            btnSelectionner.Location = new Point(144, 236);
            btnSelectionner.Name = "btnSelectionner";
            btnSelectionner.Size = new Size(115, 29);
            btnSelectionner.TabIndex = 6;
            btnSelectionner.Text = "Selectionner";
            btnSelectionner.UseVisualStyleBackColor = true;
            btnSelectionner.Click += btnSelectionner_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(17, 236);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(111, 29);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // txtAuteur
            // 
            txtAuteur.Location = new Point(20, 183);
            txtAuteur.Name = "txtAuteur";
            txtAuteur.Size = new Size(239, 27);
            txtAuteur.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 150);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 3;
            label3.Text = "Auteur";
            // 
            // txtTitre
            // 
            txtTitre.Location = new Point(21, 101);
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(239, 27);
            txtTitre.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 68);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 1;
            label2.Text = "Titre ";
            // 
            // btnEmprunter
            // 
            btnEmprunter.Location = new Point(20, 132);
            btnEmprunter.Name = "btnEmprunter";
            btnEmprunter.Size = new Size(238, 29);
            btnEmprunter.TabIndex = 10;
            btnEmprunter.Text = "Emprunter";
            btnEmprunter.UseVisualStyleBackColor = true;
            btnEmprunter.Click += btnEmprunter_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(94, 23);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 0;
            label1.Text = "Gestion emprunt";
            // 
            // dgvListe
            // 
            dgvListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListe.Location = new Point(334, 60);
            dgvListe.Name = "dgvListe";
            dgvListe.RowHeadersWidth = 51;
            dgvListe.Size = new Size(668, 639);
            dgvListe.TabIndex = 1;
            // 
            // cbbAffichage
            // 
            cbbAffichage.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbAffichage.FormattingEnabled = true;
            cbbAffichage.Location = new Point(825, 26);
            cbbAffichage.Name = "cbbAffichage";
            cbbAffichage.Size = new Size(177, 28);
            cbbAffichage.TabIndex = 2;
            cbbAffichage.SelectedIndexChanged += cbbAffichage_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(684, 29);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 3;
            label4.Text = "Choix d'affichage";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtNomEmprunteur);
            groupBox2.Controls.Add(btnEmprunter);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 476);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(275, 183);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            // 
            // txtNomEmprunteur
            // 
            txtNomEmprunteur.Location = new Point(19, 84);
            txtNomEmprunteur.Name = "txtNomEmprunteur";
            txtNomEmprunteur.Size = new Size(239, 27);
            txtNomEmprunteur.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 51);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 3;
            label5.Text = "Nom d'empruteur";
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(12, 670);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(275, 29);
            btnQuitter.TabIndex = 11;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 729);
            ControlBox = false;
            Controls.Add(btnQuitter);
            Controls.Add(groupBox2);
            Controls.Add(label4);
            Controls.Add(cbbAffichage);
            Controls.Add(dgvListe);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListe).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnAjouter;
        private TextBox txtAuteur;
        private Label label3;
        private TextBox txtTitre;
        private Label label2;
        private Label label1;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnSelectionner;
        private DataGridView dgvListe;
        private ComboBox cbbAffichage;
        private Label label4;
        private Button btnEmprunter;
        private Button btnRendre;
        private GroupBox groupBox2;
        private TextBox txtNomEmprunteur;
        private Label label5;
        private Label label6;
        private Button btnQuitter;
    }
}
