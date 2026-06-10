namespace GSB
{
    partial class se_connecter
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
            label_utilisateur = new Label();
            label_mdp_connection = new Label();
            link_label_inscription = new LinkLabel();
            label_ou_inscription = new Label();
            text_box_utilisateur_connection = new TextBox();
            text_box_mdp_connection = new TextBox();
            label1 = new Label();
            button_se_connecter = new Button();
            label2 = new Label();
            //SuspendLayout();
            // 
            // label_utilisateur
            // 
            label_utilisateur.Anchor = AnchorStyles.None;
            label_utilisateur.AutoSize = true;
            label_utilisateur.Location = new Point(121, 180);
            label_utilisateur.Name = "label_utilisateur";
            label_utilisateur.Size = new Size(46, 20);
            label_utilisateur.TabIndex = 0;
            label_utilisateur.Text = "Email";
            // 
            // label_mdp_connection
            // 
            label_mdp_connection.Anchor = AnchorStyles.None;
            label_mdp_connection.AutoSize = true;
            label_mdp_connection.Location = new Point(121, 247);
            label_mdp_connection.Name = "label_mdp_connection";
            label_mdp_connection.Size = new Size(98, 20);
            label_mdp_connection.TabIndex = 1;
            label_mdp_connection.Text = "Mot de passe";
            // 
            // link_label_inscription
            // 
            link_label_inscription.Anchor = AnchorStyles.None;
            link_label_inscription.AutoSize = true;
            link_label_inscription.LinkColor = Color.DarkViolet;
            link_label_inscription.Location = new Point(216, 443);
            link_label_inscription.Name = "link_label_inscription";
            link_label_inscription.Size = new Size(65, 20);
            link_label_inscription.TabIndex = 2;
            link_label_inscription.TabStop = true;
            link_label_inscription.Text = "s'inscrire";
            link_label_inscription.LinkClicked += link_label_inscription_LinkClicked;
            // 
            // label_ou_inscription
            // 
            label_ou_inscription.Anchor = AnchorStyles.None;
            label_ou_inscription.AutoSize = true;
            label_ou_inscription.Location = new Point(189, 443);
            label_ou_inscription.Name = "label_ou_inscription";
            label_ou_inscription.Size = new Size(26, 20);
            label_ou_inscription.TabIndex = 3;
            label_ou_inscription.Text = "ou";
            // 
            // text_box_utilisateur_connection
            // 
            text_box_utilisateur_connection.Anchor = AnchorStyles.None;
            text_box_utilisateur_connection.Location = new Point(121, 203);
            text_box_utilisateur_connection.Name = "text_box_utilisateur_connection";
            text_box_utilisateur_connection.Size = new Size(218, 27);
            text_box_utilisateur_connection.TabIndex = 4;
            // 
            // text_box_mdp_connection
            // 
            text_box_mdp_connection.Anchor = AnchorStyles.None;
            text_box_mdp_connection.Location = new Point(121, 270);
            text_box_mdp_connection.Name = "text_box_mdp_connection";
            text_box_mdp_connection.Size = new Size(218, 27);
            text_box_mdp_connection.TabIndex = 5;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(140, 417);
            label1.Name = "label1";
            label1.Size = new Size(183, 20);
            label1.TabIndex = 6;
            label1.Text = "_____________________________";
            // 
            // button_se_connecter
            // 
            button_se_connecter.Anchor = AnchorStyles.None;
            button_se_connecter.BackColor = Color.DarkViolet;
            button_se_connecter.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button_se_connecter.ForeColor = Color.White;
            button_se_connecter.Location = new Point(121, 348);
            button_se_connecter.Name = "button_se_connecter";
            button_se_connecter.Size = new Size(212, 66);
            button_se_connecter.TabIndex = 7;
            button_se_connecter.Text = "Se Connecter";
            button_se_connecter.UseVisualStyleBackColor = false;
            button_se_connecter.Click += button_se_connecter_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 30.2F, FontStyle.Bold);
            label2.ForeColor = Color.DarkOrchid;
            label2.Location = new Point(93, 79);
            label2.Name = "label2";
            label2.Size = new Size(286, 68);
            label2.TabIndex = 8;
            label2.Text = "Connexion";
            // 
            // se_connecter
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(469, 552);
            Controls.Add(label2);
            Controls.Add(button_se_connecter);
            Controls.Add(label1);
            Controls.Add(text_box_mdp_connection);
            Controls.Add(text_box_utilisateur_connection);
            Controls.Add(label_ou_inscription);
            Controls.Add(link_label_inscription);
            Controls.Add(label_mdp_connection);
            Controls.Add(label_utilisateur);
            Name = "se_connecter";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_utilisateur;
        private Label label_mdp_connection;
        private LinkLabel link_label_inscription;
        private Label label_ou_inscription;
        private TextBox text_box_utilisateur_connection;
        private TextBox text_box_mdp_connection;
        private Label label1;
        private Button button_se_connecter;
        private Label label2;
    }
}
