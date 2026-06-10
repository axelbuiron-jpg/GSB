namespace GSB
{
    partial class Creation_patient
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
            date_timer_picker_creation_date_de_naissance = new DateTimePicker();
            text_box_creation_num_secu = new TextBox();
            text_box_creation_prenom = new TextBox();
            text_box_creation_pathologie = new TextBox();
            text_box_creation_nom = new TextBox();
            numeric_up_down_creation_taille = new NumericUpDown();
            numeric_up_down_creation_poids = new NumericUpDown();
            combo_box_creation_sexe = new ComboBox();
            label_creation_poids = new Label();
            label_creation_prenom = new Label();
            label_creation_taille = new Label();
            label_creation_secu_social = new Label();
            label_creation_date_de_naissance = new Label();
            label_creation_nom = new Label();
            label_creation_sexe = new Label();
            label_creation_pathologies = new Label();
            button_creation_creer = new Button();
            label1 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_creation_taille).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_creation_poids).BeginInit();
            SuspendLayout();
            // 
            // date_timer_picker_creation_date_de_naissance
            // 
            date_timer_picker_creation_date_de_naissance.Anchor = AnchorStyles.None;
            date_timer_picker_creation_date_de_naissance.Location = new Point(519, 149);
            date_timer_picker_creation_date_de_naissance.Name = "date_timer_picker_creation_date_de_naissance";
            date_timer_picker_creation_date_de_naissance.Size = new Size(250, 27);
            date_timer_picker_creation_date_de_naissance.TabIndex = 41;
            // 
            // text_box_creation_num_secu
            // 
            text_box_creation_num_secu.Anchor = AnchorStyles.None;
            text_box_creation_num_secu.Location = new Point(492, 311);
            text_box_creation_num_secu.Name = "text_box_creation_num_secu";
            text_box_creation_num_secu.Size = new Size(211, 27);
            text_box_creation_num_secu.TabIndex = 40;
            // 
            // text_box_creation_prenom
            // 
            text_box_creation_prenom.Anchor = AnchorStyles.None;
            text_box_creation_prenom.Location = new Point(255, 149);
            text_box_creation_prenom.Name = "text_box_creation_prenom";
            text_box_creation_prenom.Size = new Size(227, 27);
            text_box_creation_prenom.TabIndex = 39;
            // 
            // text_box_creation_pathologie
            // 
            text_box_creation_pathologie.Anchor = AnchorStyles.None;
            text_box_creation_pathologie.Location = new Point(15, 221);
            text_box_creation_pathologie.Name = "text_box_creation_pathologie";
            text_box_creation_pathologie.Size = new Size(754, 27);
            text_box_creation_pathologie.TabIndex = 38;
            // 
            // text_box_creation_nom
            // 
            text_box_creation_nom.Anchor = AnchorStyles.None;
            text_box_creation_nom.Location = new Point(12, 149);
            text_box_creation_nom.Name = "text_box_creation_nom";
            text_box_creation_nom.Size = new Size(202, 27);
            text_box_creation_nom.TabIndex = 37;
            // 
            // numeric_up_down_creation_taille
            // 
            numeric_up_down_creation_taille.Anchor = AnchorStyles.None;
            numeric_up_down_creation_taille.Location = new Point(185, 310);
            numeric_up_down_creation_taille.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numeric_up_down_creation_taille.Name = "numeric_up_down_creation_taille";
            numeric_up_down_creation_taille.Size = new Size(120, 27);
            numeric_up_down_creation_taille.TabIndex = 36;
            // 
            // numeric_up_down_creation_poids
            // 
            numeric_up_down_creation_poids.Anchor = AnchorStyles.None;
            numeric_up_down_creation_poids.Location = new Point(63, 309);
            numeric_up_down_creation_poids.Maximum = new decimal(new int[] { 4000, 0, 0, 0 });
            numeric_up_down_creation_poids.Name = "numeric_up_down_creation_poids";
            numeric_up_down_creation_poids.Size = new Size(91, 27);
            numeric_up_down_creation_poids.TabIndex = 35;
            // 
            // combo_box_creation_sexe
            // 
            combo_box_creation_sexe.Anchor = AnchorStyles.None;
            combo_box_creation_sexe.FormattingEnabled = true;
            combo_box_creation_sexe.Items.AddRange(new object[] { "Homme", "Femme" });
            combo_box_creation_sexe.Location = new Point(333, 310);
            combo_box_creation_sexe.Name = "combo_box_creation_sexe";
            combo_box_creation_sexe.Size = new Size(120, 28);
            combo_box_creation_sexe.TabIndex = 34;
            // 
            // label_creation_poids
            // 
            label_creation_poids.Anchor = AnchorStyles.None;
            label_creation_poids.AutoSize = true;
            label_creation_poids.Location = new Point(63, 287);
            label_creation_poids.Name = "label_creation_poids";
            label_creation_poids.Size = new Size(44, 20);
            label_creation_poids.TabIndex = 32;
            label_creation_poids.Text = "Poids";
            // 
            // label_creation_prenom
            // 
            label_creation_prenom.Anchor = AnchorStyles.None;
            label_creation_prenom.AutoSize = true;
            label_creation_prenom.Location = new Point(255, 126);
            label_creation_prenom.Name = "label_creation_prenom";
            label_creation_prenom.Size = new Size(60, 20);
            label_creation_prenom.TabIndex = 31;
            label_creation_prenom.Text = "Prénom";
            // 
            // label_creation_taille
            // 
            label_creation_taille.Anchor = AnchorStyles.None;
            label_creation_taille.AutoSize = true;
            label_creation_taille.Location = new Point(185, 287);
            label_creation_taille.Name = "label_creation_taille";
            label_creation_taille.Size = new Size(43, 20);
            label_creation_taille.TabIndex = 30;
            label_creation_taille.Text = "Taille";
            // 
            // label_creation_secu_social
            // 
            label_creation_secu_social.Anchor = AnchorStyles.None;
            label_creation_secu_social.AutoSize = true;
            label_creation_secu_social.Location = new Point(492, 288);
            label_creation_secu_social.Name = "label_creation_secu_social";
            label_creation_secu_social.Size = new Size(193, 20);
            label_creation_secu_social.TabIndex = 29;
            label_creation_secu_social.Text = "Numéro de Sécurité Sociale";
            // 
            // label_creation_date_de_naissance
            // 
            label_creation_date_de_naissance.Anchor = AnchorStyles.None;
            label_creation_date_de_naissance.AutoSize = true;
            label_creation_date_de_naissance.Location = new Point(519, 126);
            label_creation_date_de_naissance.Name = "label_creation_date_de_naissance";
            label_creation_date_de_naissance.Size = new Size(129, 20);
            label_creation_date_de_naissance.TabIndex = 28;
            label_creation_date_de_naissance.Text = "Date de naissance";
            // 
            // label_creation_nom
            // 
            label_creation_nom.Anchor = AnchorStyles.None;
            label_creation_nom.AutoSize = true;
            label_creation_nom.Location = new Point(15, 126);
            label_creation_nom.Name = "label_creation_nom";
            label_creation_nom.Size = new Size(42, 20);
            label_creation_nom.TabIndex = 27;
            label_creation_nom.Text = "Nom";
            // 
            // label_creation_sexe
            // 
            label_creation_sexe.Anchor = AnchorStyles.None;
            label_creation_sexe.AutoSize = true;
            label_creation_sexe.Location = new Point(333, 287);
            label_creation_sexe.Name = "label_creation_sexe";
            label_creation_sexe.Size = new Size(40, 20);
            label_creation_sexe.TabIndex = 26;
            label_creation_sexe.Text = "Sexe";
            // 
            // label_creation_pathologies
            // 
            label_creation_pathologies.Anchor = AnchorStyles.None;
            label_creation_pathologies.AutoSize = true;
            label_creation_pathologies.Location = new Point(356, 198);
            label_creation_pathologies.Name = "label_creation_pathologies";
            label_creation_pathologies.Size = new Size(86, 20);
            label_creation_pathologies.TabIndex = 25;
            label_creation_pathologies.Text = "Pathologies";
            // 
            // button_creation_creer
            // 
            button_creation_creer.Anchor = AnchorStyles.None;
            button_creation_creer.BackColor = Color.Lime;
            button_creation_creer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button_creation_creer.Location = new Point(303, 374);
            button_creation_creer.Name = "button_creation_creer";
            button_creation_creer.Size = new Size(179, 64);
            button_creation_creer.TabIndex = 24;
            button_creation_creer.Text = "Créer";
            button_creation_creer.UseVisualStyleBackColor = false;
            button_creation_creer.Click += button_creation_creer_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.DarkViolet;
            label1.Location = new Point(216, 23);
            label1.Name = "label1";
            label1.Size = new Size(345, 57);
            label1.TabIndex = 42;
            label1.Text = "Création Patient";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkViolet;
            button1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(740, 397);
            button1.Name = "button1";
            button1.Size = new Size(48, 41);
            button1.TabIndex = 43;
            button1.Text = "\t⮐";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Creation_patient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(date_timer_picker_creation_date_de_naissance);
            Controls.Add(text_box_creation_num_secu);
            Controls.Add(text_box_creation_prenom);
            Controls.Add(text_box_creation_pathologie);
            Controls.Add(text_box_creation_nom);
            Controls.Add(numeric_up_down_creation_taille);
            Controls.Add(numeric_up_down_creation_poids);
            Controls.Add(combo_box_creation_sexe);
            Controls.Add(label_creation_poids);
            Controls.Add(label_creation_prenom);
            Controls.Add(label_creation_taille);
            Controls.Add(label_creation_secu_social);
            Controls.Add(label_creation_date_de_naissance);
            Controls.Add(label_creation_nom);
            Controls.Add(label_creation_sexe);
            Controls.Add(label_creation_pathologies);
            Controls.Add(button_creation_creer);
            Name = "Creation_patient";
            Text = "Creation_patient";
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_creation_taille).EndInit();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_creation_poids).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker date_timer_picker_creation_date_de_naissance;
        private TextBox text_box_creation_num_secu;
        private TextBox text_box_creation_prenom;
        private TextBox text_box_creation_pathologie;
        private TextBox text_box_creation_nom;
        private NumericUpDown numeric_up_down_creation_taille;
        private NumericUpDown numeric_up_down_creation_poids;
        private ComboBox combo_box_creation_sexe;
        private Label label_creation_poids;
        private Label label_creation_prenom;
        private Label label_creation_taille;
        private Label label_creation_secu_social;
        private Label label_creation_date_de_naissance;
        private Label label_creation_nom;
        private Label label_creation_sexe;
        private Label label_creation_pathologies;
        private Button button_creation_creer;
        private Label label1;
        private Button button1;
    }
}