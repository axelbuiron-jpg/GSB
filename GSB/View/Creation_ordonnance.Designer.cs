namespace GSB
{
    partial class Creation_ordonnance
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
            combo_box_ordonance_medicament = new ComboBox();
            combo_box_ordonance_date_limite = new ComboBox();
            combo_box_ordonance_frequence = new ComboBox();
            label_ordonance_medicament = new Label();
            label2label_ordonance_frequence = new Label();
            label_ordonance_frequence_unite = new Label();
            label_ordonance_date_limite = new Label();
            label_ordonance_date_limite_unite = new Label();
            numeric_up_down_ordonance_frequence = new NumericUpDown();
            numeric_up_down_ordonance_date_limite = new NumericUpDown();
            button_ordonance_valider = new Button();
            label10 = new Label();
            data_grid_view_ordonance = new DataGridView();
            Médicament = new DataGridViewTextBoxColumn();
            Fréquence = new DataGridViewTextBoxColumn();
            Durée = new DataGridViewTextBoxColumn();
            button_ordonance_generer = new Button();
            button_ordonance_supprimer = new Button();
            label1 = new Label();
            button_creation_ordonance_retour = new Button();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_ordonance_frequence).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_ordonance_date_limite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)data_grid_view_ordonance).BeginInit();
            SuspendLayout();
            // 
            // combo_box_ordonance_medicament
            // 
            combo_box_ordonance_medicament.Anchor = AnchorStyles.None;
            combo_box_ordonance_medicament.FormattingEnabled = true;
            combo_box_ordonance_medicament.Location = new Point(235, 105);
            combo_box_ordonance_medicament.Name = "combo_box_ordonance_medicament";
            combo_box_ordonance_medicament.Size = new Size(288, 28);
            combo_box_ordonance_medicament.TabIndex = 0;
            // 
            // combo_box_ordonance_date_limite
            // 
            combo_box_ordonance_date_limite.Anchor = AnchorStyles.None;
            combo_box_ordonance_date_limite.FormattingEnabled = true;
            combo_box_ordonance_date_limite.Items.AddRange(new object[] { "jour", "semaine", "mois", "an" });
            combo_box_ordonance_date_limite.Location = new Point(597, 177);
            combo_box_ordonance_date_limite.Name = "combo_box_ordonance_date_limite";
            combo_box_ordonance_date_limite.Size = new Size(94, 28);
            combo_box_ordonance_date_limite.TabIndex = 2;
            // 
            // combo_box_ordonance_frequence
            // 
            combo_box_ordonance_frequence.Anchor = AnchorStyles.None;
            combo_box_ordonance_frequence.FormattingEnabled = true;
            combo_box_ordonance_frequence.Items.AddRange(new object[] { "heure", "jour", "semaine", "mois", "an" });
            combo_box_ordonance_frequence.Location = new Point(288, 178);
            combo_box_ordonance_frequence.Name = "combo_box_ordonance_frequence";
            combo_box_ordonance_frequence.Size = new Size(85, 28);
            combo_box_ordonance_frequence.TabIndex = 3;
            // 
            // label_ordonance_medicament
            // 
            label_ordonance_medicament.Anchor = AnchorStyles.None;
            label_ordonance_medicament.AutoSize = true;
            label_ordonance_medicament.Location = new Point(317, 82);
            label_ordonance_medicament.Name = "label_ordonance_medicament";
            label_ordonance_medicament.Size = new Size(129, 20);
            label_ordonance_medicament.TabIndex = 4;
            label_ordonance_medicament.Text = "Nom médicament";
            // 
            // label2label_ordonance_frequence
            // 
            label2label_ordonance_frequence.Anchor = AnchorStyles.None;
            label2label_ordonance_frequence.AutoSize = true;
            label2label_ordonance_frequence.Location = new Point(159, 156);
            label2label_ordonance_frequence.Name = "label2label_ordonance_frequence";
            label2label_ordonance_frequence.Size = new Size(77, 20);
            label2label_ordonance_frequence.TabIndex = 5;
            label2label_ordonance_frequence.Text = "Fréquence";
            // 
            // label_ordonance_frequence_unite
            // 
            label_ordonance_frequence_unite.Anchor = AnchorStyles.None;
            label_ordonance_frequence_unite.AutoSize = true;
            label_ordonance_frequence_unite.Location = new Point(307, 155);
            label_ordonance_frequence_unite.Name = "label_ordonance_frequence_unite";
            label_ordonance_frequence_unite.Size = new Size(44, 20);
            label_ordonance_frequence_unite.TabIndex = 6;
            label_ordonance_frequence_unite.Text = "Unité";
            // 
            // label_ordonance_date_limite
            // 
            label_ordonance_date_limite.Anchor = AnchorStyles.None;
            label_ordonance_date_limite.AutoSize = true;
            label_ordonance_date_limite.Location = new Point(432, 156);
            label_ordonance_date_limite.Name = "label_ordonance_date_limite";
            label_ordonance_date_limite.Size = new Size(153, 20);
            label_ordonance_date_limite.TabIndex = 9;
            label_ordonance_date_limite.Text = "Durée de prescription";
            // 
            // label_ordonance_date_limite_unite
            // 
            label_ordonance_date_limite_unite.Anchor = AnchorStyles.None;
            label_ordonance_date_limite_unite.AutoSize = true;
            label_ordonance_date_limite_unite.Location = new Point(623, 156);
            label_ordonance_date_limite_unite.Name = "label_ordonance_date_limite_unite";
            label_ordonance_date_limite_unite.Size = new Size(44, 20);
            label_ordonance_date_limite_unite.TabIndex = 10;
            label_ordonance_date_limite_unite.Text = "Unité";
            // 
            // numeric_up_down_ordonance_frequence
            // 
            numeric_up_down_ordonance_frequence.Anchor = AnchorStyles.None;
            numeric_up_down_ordonance_frequence.Location = new Point(133, 179);
            numeric_up_down_ordonance_frequence.Name = "numeric_up_down_ordonance_frequence";
            numeric_up_down_ordonance_frequence.Size = new Size(140, 27);
            numeric_up_down_ordonance_frequence.TabIndex = 12;
            // 
            // numeric_up_down_ordonance_date_limite
            // 
            numeric_up_down_ordonance_date_limite.Anchor = AnchorStyles.None;
            numeric_up_down_ordonance_date_limite.Location = new Point(432, 178);
            numeric_up_down_ordonance_date_limite.Name = "numeric_up_down_ordonance_date_limite";
            numeric_up_down_ordonance_date_limite.Size = new Size(150, 27);
            numeric_up_down_ordonance_date_limite.TabIndex = 13;
            // 
            // button_ordonance_valider
            // 
            button_ordonance_valider.Anchor = AnchorStyles.None;
            button_ordonance_valider.BackColor = Color.Lime;
            button_ordonance_valider.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button_ordonance_valider.Location = new Point(321, 235);
            button_ordonance_valider.Name = "button_ordonance_valider";
            button_ordonance_valider.Size = new Size(142, 67);
            button_ordonance_valider.TabIndex = 14;
            button_ordonance_valider.Text = "Valider";
            button_ordonance_valider.UseVisualStyleBackColor = false;
            button_ordonance_valider.Click += button_ordonance_valider_Click;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.None;
            label10.AutoSize = true;
            label10.Location = new Point(18, 305);
            label10.Name = "label10";
            label10.Size = new Size(771, 20);
            label10.TabIndex = 15;
            label10.Text = "_______________________________________________________________________________________________________________________________";
            // 
            // data_grid_view_ordonance
            // 
            data_grid_view_ordonance.Anchor = AnchorStyles.None;
            data_grid_view_ordonance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            data_grid_view_ordonance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            data_grid_view_ordonance.Columns.AddRange(new DataGridViewColumn[] { Médicament, Fréquence, Durée });
            data_grid_view_ordonance.Location = new Point(18, 328);
            data_grid_view_ordonance.Name = "data_grid_view_ordonance";
            data_grid_view_ordonance.RowHeadersWidth = 51;
            data_grid_view_ordonance.Size = new Size(771, 126);
            data_grid_view_ordonance.TabIndex = 16;
            // 
            // Médicament
            // 
            Médicament.HeaderText = "Médicament";
            Médicament.MinimumWidth = 6;
            Médicament.Name = "Médicament";
            // 
            // Fréquence
            // 
            Fréquence.HeaderText = "Fréquence";
            Fréquence.MinimumWidth = 6;
            Fréquence.Name = "Fréquence";
            // 
            // Durée
            // 
            Durée.HeaderText = "Durée";
            Durée.MinimumWidth = 6;
            Durée.Name = "Durée";
            // 
            // button_ordonance_generer
            // 
            button_ordonance_generer.Anchor = AnchorStyles.None;
            button_ordonance_generer.BackColor = Color.DarkViolet;
            button_ordonance_generer.DialogResult = DialogResult.Continue;
            button_ordonance_generer.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button_ordonance_generer.ForeColor = Color.White;
            button_ordonance_generer.Location = new Point(266, 460);
            button_ordonance_generer.Name = "button_ordonance_generer";
            button_ordonance_generer.Size = new Size(273, 51);
            button_ordonance_generer.TabIndex = 17;
            button_ordonance_generer.Text = "Générer l'ordonance";
            button_ordonance_generer.UseVisualStyleBackColor = false;
            button_ordonance_generer.Click += button_ordonance_generer_Click;
            // 
            // button_ordonance_supprimer
            // 
            button_ordonance_supprimer.Anchor = AnchorStyles.None;
            button_ordonance_supprimer.BackColor = Color.Red;
            button_ordonance_supprimer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button_ordonance_supprimer.ForeColor = Color.Black;
            button_ordonance_supprimer.Location = new Point(643, 460);
            button_ordonance_supprimer.Name = "button_ordonance_supprimer";
            button_ordonance_supprimer.Size = new Size(145, 57);
            button_ordonance_supprimer.TabIndex = 18;
            button_ordonance_supprimer.Text = "Supprimer le médicament";
            button_ordonance_supprimer.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.DarkViolet;
            label1.Location = new Point(166, 9);
            label1.Name = "label1";
            label1.Size = new Size(441, 57);
            label1.TabIndex = 19;
            label1.Text = "Création ordonnance";
            // 
            // button_creation_ordonance_retour
            // 
            button_creation_ordonance_retour.BackColor = Color.DarkViolet;
            button_creation_ordonance_retour.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button_creation_ordonance_retour.ForeColor = SystemColors.Control;
            button_creation_ordonance_retour.Location = new Point(740, 9);
            button_creation_ordonance_retour.Name = "button_creation_ordonance_retour";
            button_creation_ordonance_retour.Size = new Size(48, 41);
            button_creation_ordonance_retour.TabIndex = 44;
            button_creation_ordonance_retour.Text = "\t⮐";
            button_creation_ordonance_retour.UseVisualStyleBackColor = false;
            button_creation_ordonance_retour.Click += button_creation_ordonance_retour_Click;
            // 
            // Creation_ordonnance
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 523);
            Controls.Add(button_creation_ordonance_retour);
            Controls.Add(label1);
            Controls.Add(button_ordonance_supprimer);
            Controls.Add(button_ordonance_generer);
            Controls.Add(data_grid_view_ordonance);
            Controls.Add(label10);
            Controls.Add(button_ordonance_valider);
            Controls.Add(numeric_up_down_ordonance_date_limite);
            Controls.Add(numeric_up_down_ordonance_frequence);
            Controls.Add(label_ordonance_date_limite_unite);
            Controls.Add(label_ordonance_date_limite);
            Controls.Add(label_ordonance_frequence_unite);
            Controls.Add(label2label_ordonance_frequence);
            Controls.Add(label_ordonance_medicament);
            Controls.Add(combo_box_ordonance_frequence);
            Controls.Add(combo_box_ordonance_date_limite);
            Controls.Add(combo_box_ordonance_medicament);
            Name = "Creation_ordonnance";
            Text = "Creation_ordonnance";
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_ordonance_frequence).EndInit();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_ordonance_date_limite).EndInit();
            ((System.ComponentModel.ISupportInitialize)data_grid_view_ordonance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox combo_box_ordonance_medicament;
        private ComboBox combo_box_ordonance_date_limite;
        private ComboBox combo_box_ordonance_frequence;
        private Label label_ordonance_medicament;
        private Label label2label_ordonance_frequence;
        private Label label_ordonance_frequence_unite;
        private Label label_ordonance_date_limite;
        private Label label_ordonance_date_limite_unite;
        private NumericUpDown numeric_up_down_ordonance_frequence;
        private NumericUpDown numeric_up_down_ordonance_date_limite;
        private Button button_ordonance_valider;
        private Label label10;
        private DataGridView data_grid_view_ordonance;
        private Button button_ordonance_generer;
        private Button button_ordonance_supprimer;
        private Label label1;
        private DataGridViewTextBoxColumn Médicament;
        private DataGridViewTextBoxColumn Fréquence;
        private DataGridViewTextBoxColumn Durée;
        private Button button_creation_ordonance_retour;
    }
}