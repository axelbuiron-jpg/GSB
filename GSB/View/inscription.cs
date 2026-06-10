using GSB.DataAccess;
using GSB.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GSB.Controllers;

namespace GSB
{
    public partial class inscription : Form
    {
        private readonly Controller _controller;

        public static class Session
        {
            public static Medecin MedecinConnecte { get; set; }
        }

        public inscription()
        {
            InitializeComponent();
            _controller = new Controller();
        }

        private void link_label_se_connecter_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var page = new se_connecter();
            page.Show();
            this.Hide();
        }

        private void button_inscription_Click(object sender, EventArgs e)
        {
            string nom = this.text_box_inscription_nom.Text;
            string prenom =this.text_box_inscription_prenom.Text;
            string num_rpps = this.text_box_inscription_rpps.Text;
            string email = this.text_box_inscription_email.Text;
            string mdp = this.text_box_inscription_mdp.Text;
            string confirm_mdp = this.text_box_inscription_mdp_confirm.Text;
            DateTime date_de_naissance = this.date_time_picker_inscription_date_de_naissance.Value;
            string specialite = this.text_box_inscription_spe.Text;

            if (nom != "" && prenom != "" && num_rpps != "" && email != "" && mdp != "" && mdp == confirm_mdp)
            {
                _controller.CreerMedecin(nom, prenom, date_de_naissance, num_rpps, specialite, email, mdp);
                Medecin medecin = new Medecin(nom, prenom, date_de_naissance, num_rpps, specialite, email, mdp);

                Session.MedecinConnecte=medecin;

                var page = new Recherche_patient();
                page.Show();
                this.Hide();
            }
        }
    }
}
