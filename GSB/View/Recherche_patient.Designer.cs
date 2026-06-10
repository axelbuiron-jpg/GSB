namespace GSB
{
    partial class Recherche_patient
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
            button_nouveau_patient = new Button();
            button_ordonance_supprimer = new Button();
            button_ordonance_creer = new Button();
            button_modifier = new Button();
            label_recherche_pathologies = new Label();
            label_recherche_sexe = new Label();
            label_recherche_nom = new Label();
            label_recherche_date_de_naissance = new Label();
            label_recherche_secu_social = new Label();
            label_recherche_patient = new Label();
            label_recherche_taille = new Label();
            label_recherche_prenom = new Label();
            label_recherche_poids = new Label();
            label10 = new Label();
            combo_box_recherche_patient = new ComboBox();
            numeric_up_down_recherche_poids = new NumericUpDown();
            text_box_recherche_nom = new TextBox();
            text_box_recherche_pathologie = new TextBox();
            text_box_recherche_prenom = new TextBox();
            text_box_recherche_num_secu = new TextBox();
            date_timer_picker_recherche_date_de_naissance = new DateTimePicker();
            data_grid_view_recherche = new DataGridView();
            text_box_sexe = new TextBox();
            text_box_recherche_taille = new TextBox();
            bouton_recherche_suppr_patient = new Button();
            bouton_recherche_ouvrir = new Button();
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_recherche_poids).BeginInit();
            ((System.ComponentModel.ISupportInitialize)data_grid_view_recherche).BeginInit();
            SuspendLayout();
            // 
            // button_nouveau_patient
            // 
            button_nouveau_patient.Anchor = AnchorStyles.None;
            button_nouveau_patient.Location = new Point(213, 30);
            button_nouveau_patient.Name = "button_nouveau_patient";
            button_nouveau_patient.Size = new Size(142, 29);
            button_nouveau_patient.TabIndex = 0;
            button_nouveau_patient.Text = "+ Nouveau Patient";
            button_nouveau_patient.UseVisualStyleBackColor = true;
            button_nouveau_patient.Click += button_nouveau_patient_Click;
            // 
            // button_ordonance_supprimer
            // 
            button_ordonance_supprimer.Anchor = AnchorStyles.None;
            button_ordonance_supprimer.Location = new Point(594, 409);
            button_ordonance_supprimer.Name = "button_ordonance_supprimer";
            button_ordonance_supprimer.Size = new Size(94, 29);
            button_ordonance_supprimer.TabIndex = 1;
            button_ordonance_supprimer.Text = "Supprimer";
            button_ordonance_supprimer.UseVisualStyleBackColor = true;
            // 
            // button_ordonance_creer
            // 
            button_ordonance_creer.Anchor = AnchorStyles.None;
            button_ordonance_creer.Location = new Point(694, 409);
            button_ordonance_creer.Name = "button_ordonance_creer";
            button_ordonance_creer.Size = new Size(94, 29);
            button_ordonance_creer.TabIndex = 2;
            button_ordonance_creer.Text = "Créer";
            button_ordonance_creer.UseVisualStyleBackColor = true;
            button_ordonance_creer.Click += button_ordonance_creer_Click;
            // 
            // button_modifier
            // 
            button_modifier.Anchor = AnchorStyles.None;
            button_modifier.Location = new Point(689, 223);
            button_modifier.Name = "button_modifier";
            button_modifier.Size = new Size(94, 29);
            button_modifier.TabIndex = 3;
            button_modifier.Text = "Modifier";
            button_modifier.UseVisualStyleBackColor = true;
            button_modifier.Click += button_modifier_Click;
            // 
            // label_recherche_pathologies
            // 
            label_recherche_pathologies.Anchor = AnchorStyles.None;
            label_recherche_pathologies.AutoSize = true;
            label_recherche_pathologies.Location = new Point(174, 131);
            label_recherche_pathologies.Name = "label_recherche_pathologies";
            label_recherche_pathologies.Size = new Size(86, 20);
            label_recherche_pathologies.TabIndex = 5;
            label_recherche_pathologies.Text = "Pathologies";
            // 
            // label_recherche_sexe
            // 
            label_recherche_sexe.Anchor = AnchorStyles.None;
            label_recherche_sexe.AutoSize = true;
            label_recherche_sexe.Location = new Point(645, 75);
            label_recherche_sexe.Name = "label_recherche_sexe";
            label_recherche_sexe.Size = new Size(40, 20);
            label_recherche_sexe.TabIndex = 6;
            label_recherche_sexe.Text = "Sexe";
            // 
            // label_recherche_nom
            // 
            label_recherche_nom.Anchor = AnchorStyles.None;
            label_recherche_nom.AutoSize = true;
            label_recherche_nom.Location = new Point(51, 75);
            label_recherche_nom.Name = "label_recherche_nom";
            label_recherche_nom.Size = new Size(42, 20);
            label_recherche_nom.TabIndex = 7;
            label_recherche_nom.Text = "Nom";
            // 
            // label_recherche_date_de_naissance
            // 
            label_recherche_date_de_naissance.Anchor = AnchorStyles.None;
            label_recherche_date_de_naissance.AutoSize = true;
            label_recherche_date_de_naissance.Location = new Point(399, 75);
            label_recherche_date_de_naissance.Name = "label_recherche_date_de_naissance";
            label_recherche_date_de_naissance.Size = new Size(129, 20);
            label_recherche_date_de_naissance.TabIndex = 8;
            label_recherche_date_de_naissance.Text = "Date de naissance";
            // 
            // label_recherche_secu_social
            // 
            label_recherche_secu_social.Anchor = AnchorStyles.None;
            label_recherche_secu_social.AutoSize = true;
            label_recherche_secu_social.Location = new Point(12, 200);
            label_recherche_secu_social.Name = "label_recherche_secu_social";
            label_recherche_secu_social.Size = new Size(193, 20);
            label_recherche_secu_social.TabIndex = 9;
            label_recherche_secu_social.Text = "Numéro de Sécurité Sociale";
            // 
            // label_recherche_patient
            // 
            label_recherche_patient.Anchor = AnchorStyles.None;
            label_recherche_patient.AutoSize = true;
            label_recherche_patient.Location = new Point(48, 9);
            label_recherche_patient.Name = "label_recherche_patient";
            label_recherche_patient.Size = new Size(54, 20);
            label_recherche_patient.TabIndex = 10;
            label_recherche_patient.Text = "Patient";
            // 
            // label_recherche_taille
            // 
            label_recherche_taille.Anchor = AnchorStyles.None;
            label_recherche_taille.AutoSize = true;
            label_recherche_taille.Location = new Point(645, 131);
            label_recherche_taille.Name = "label_recherche_taille";
            label_recherche_taille.Size = new Size(43, 20);
            label_recherche_taille.TabIndex = 11;
            label_recherche_taille.Text = "Taille";
            // 
            // label_recherche_prenom
            // 
            label_recherche_prenom.Anchor = AnchorStyles.None;
            label_recherche_prenom.AutoSize = true;
            label_recherche_prenom.Location = new Point(211, 75);
            label_recherche_prenom.Name = "label_recherche_prenom";
            label_recherche_prenom.Size = new Size(60, 20);
            label_recherche_prenom.TabIndex = 12;
            label_recherche_prenom.Text = "Prénom";
            // 
            // label_recherche_poids
            // 
            label_recherche_poids.Anchor = AnchorStyles.None;
            label_recherche_poids.AutoSize = true;
            label_recherche_poids.Location = new Point(490, 131);
            label_recherche_poids.Name = "label_recherche_poids";
            label_recherche_poids.Size = new Size(44, 20);
            label_recherche_poids.TabIndex = 13;
            label_recherche_poids.Text = "Poids";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.None;
            label10.AutoSize = true;
            label10.Location = new Point(12, 255);
            label10.Name = "label10";
            label10.Size = new Size(771, 20);
            label10.TabIndex = 14;
            label10.Text = "_______________________________________________________________________________________________________________________________";
            // 
            // combo_box_recherche_patient
            // 
            combo_box_recherche_patient.Anchor = AnchorStyles.None;
            combo_box_recherche_patient.FormattingEnabled = true;
            combo_box_recherche_patient.Location = new Point(9, 32);
            combo_box_recherche_patient.Name = "combo_box_recherche_patient";
            combo_box_recherche_patient.Size = new Size(151, 28);
            combo_box_recherche_patient.TabIndex = 15;
            combo_box_recherche_patient.SelectedIndexChanged += combo_box_recherche_patient_SelectedIndexChanged;
            // 
            // numeric_up_down_recherche_poids
            // 
            numeric_up_down_recherche_poids.Anchor = AnchorStyles.None;
            numeric_up_down_recherche_poids.Location = new Point(469, 154);
            numeric_up_down_recherche_poids.Name = "numeric_up_down_recherche_poids";
            numeric_up_down_recherche_poids.ReadOnly = true;
            numeric_up_down_recherche_poids.Size = new Size(91, 27);
            numeric_up_down_recherche_poids.TabIndex = 17;
            // 
            // text_box_recherche_nom
            // 
            text_box_recherche_nom.Anchor = AnchorStyles.None;
            text_box_recherche_nom.Location = new Point(12, 98);
            text_box_recherche_nom.Name = "text_box_recherche_nom";
            text_box_recherche_nom.Size = new Size(125, 27);
            text_box_recherche_nom.TabIndex = 19;
            // 
            // text_box_recherche_pathologie
            // 
            text_box_recherche_pathologie.Anchor = AnchorStyles.None;
            text_box_recherche_pathologie.Location = new Point(12, 154);
            text_box_recherche_pathologie.Name = "text_box_recherche_pathologie";
            text_box_recherche_pathologie.ReadOnly = true;
            text_box_recherche_pathologie.Size = new Size(427, 27);
            text_box_recherche_pathologie.TabIndex = 20;
            // 
            // text_box_recherche_prenom
            // 
            text_box_recherche_prenom.Anchor = AnchorStyles.None;
            text_box_recherche_prenom.Location = new Point(174, 97);
            text_box_recherche_prenom.Name = "text_box_recherche_prenom";
            text_box_recherche_prenom.Size = new Size(135, 27);
            text_box_recherche_prenom.TabIndex = 21;
            // 
            // text_box_recherche_num_secu
            // 
            text_box_recherche_num_secu.Anchor = AnchorStyles.None;
            text_box_recherche_num_secu.Location = new Point(9, 223);
            text_box_recherche_num_secu.Name = "text_box_recherche_num_secu";
            text_box_recherche_num_secu.ReadOnly = true;
            text_box_recherche_num_secu.Size = new Size(196, 27);
            text_box_recherche_num_secu.TabIndex = 22;
            // 
            // date_timer_picker_recherche_date_de_naissance
            // 
            date_timer_picker_recherche_date_de_naissance.Anchor = AnchorStyles.None;
            date_timer_picker_recherche_date_de_naissance.Enabled = false;
            date_timer_picker_recherche_date_de_naissance.Location = new Point(337, 97);
            date_timer_picker_recherche_date_de_naissance.Name = "date_timer_picker_recherche_date_de_naissance";
            date_timer_picker_recherche_date_de_naissance.Size = new Size(250, 27);
            date_timer_picker_recherche_date_de_naissance.TabIndex = 23;
            // 
            // data_grid_view_recherche
            // 
            data_grid_view_recherche.AllowUserToAddRows = false;
            data_grid_view_recherche.AllowUserToDeleteRows = false;
            data_grid_view_recherche.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            data_grid_view_recherche.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            data_grid_view_recherche.Location = new Point(12, 278);
            data_grid_view_recherche.Name = "data_grid_view_recherche";
            data_grid_view_recherche.RowHeadersWidth = 51;
            data_grid_view_recherche.Size = new Size(776, 125);
            data_grid_view_recherche.TabIndex = 24;
            // 
            // text_box_sexe
            // 
            text_box_sexe.Location = new Point(605, 97);
            text_box_sexe.Name = "text_box_sexe";
            text_box_sexe.Size = new Size(125, 27);
            text_box_sexe.TabIndex = 25;
            // 
            // text_box_recherche_taille
            // 
            text_box_recherche_taille.Location = new Point(605, 154);
            text_box_recherche_taille.Name = "text_box_recherche_taille";
            text_box_recherche_taille.Size = new Size(125, 27);
            text_box_recherche_taille.TabIndex = 26;
            // 
            // bouton_recherche_suppr_patient
            // 
            bouton_recherche_suppr_patient.Location = new Point(533, 223);
            bouton_recherche_suppr_patient.Name = "bouton_recherche_suppr_patient";
            bouton_recherche_suppr_patient.Size = new Size(150, 29);
            bouton_recherche_suppr_patient.TabIndex = 27;
            bouton_recherche_suppr_patient.Text = "Supprimer patient";
            bouton_recherche_suppr_patient.UseVisualStyleBackColor = true;
            bouton_recherche_suppr_patient.Click += bouton_recherche_suppr_patient_Click;
            // 
            // bouton_recherche_ouvrir
            // 
            bouton_recherche_ouvrir.Location = new Point(494, 409);
            bouton_recherche_ouvrir.Name = "bouton_recherche_ouvrir";
            bouton_recherche_ouvrir.Size = new Size(94, 29);
            bouton_recherche_ouvrir.TabIndex = 28;
            bouton_recherche_ouvrir.Text = "Ouvrir";
            bouton_recherche_ouvrir.UseVisualStyleBackColor = true;
            bouton_recherche_ouvrir.Click += bouton_recherche_ouvrir_Click;
            // 
            // Recherche_patient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bouton_recherche_ouvrir);
            Controls.Add(bouton_recherche_suppr_patient);
            Controls.Add(text_box_recherche_taille);
            Controls.Add(text_box_sexe);
            Controls.Add(data_grid_view_recherche);
            Controls.Add(date_timer_picker_recherche_date_de_naissance);
            Controls.Add(text_box_recherche_num_secu);
            Controls.Add(text_box_recherche_prenom);
            Controls.Add(text_box_recherche_pathologie);
            Controls.Add(text_box_recherche_nom);
            Controls.Add(numeric_up_down_recherche_poids);
            Controls.Add(combo_box_recherche_patient);
            Controls.Add(label10);
            Controls.Add(label_recherche_poids);
            Controls.Add(label_recherche_prenom);
            Controls.Add(label_recherche_taille);
            Controls.Add(label_recherche_patient);
            Controls.Add(label_recherche_secu_social);
            Controls.Add(label_recherche_date_de_naissance);
            Controls.Add(label_recherche_nom);
            Controls.Add(label_recherche_sexe);
            Controls.Add(label_recherche_pathologies);
            Controls.Add(button_modifier);
            Controls.Add(button_ordonance_creer);
            Controls.Add(button_ordonance_supprimer);
            Controls.Add(button_nouveau_patient);
            Name = "Recherche_patient";
            Text = "Recherche_patient";
            ((System.ComponentModel.ISupportInitialize)numeric_up_down_recherche_poids).EndInit();
            ((System.ComponentModel.ISupportInitialize)data_grid_view_recherche).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_nouveau_patient;
        private Button button_ordonance_supprimer;
        private Button button_ordonance_creer;
        private Button button_modifier;
        private Label label_recherche_pathologies;
        private Label label_recherche_sexe;
        private Label label_recherche_nom;
        private Label label_recherche_date_de_naissance;
        private Label label_recherche_secu_social;
        private Label label_recherche_patient;
        private Label label_recherche_taille;
        private Label label_recherche_prenom;
        private Label label_recherche_poids;
        private Label label10;
        private ComboBox combo_box_recherche_patient;
        private NumericUpDown numeric_up_down_recherche_poids;
        private TextBox text_box_recherche_nom;
        private TextBox text_box_recherche_pathologie;
        private TextBox text_box_recherche_prenom;
        private TextBox text_box_recherche_num_secu;
        private DateTimePicker date_timer_picker_recherche_date_de_naissance;
        private DataGridView data_grid_view_recherche;
        private TextBox text_box_sexe;
        private TextBox text_box_recherche_taille;
        private Button bouton_recherche_suppr_patient;
        private Button bouton_recherche_ouvrir;
    }
}