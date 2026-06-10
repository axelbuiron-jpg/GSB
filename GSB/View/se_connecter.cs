using GSB.Controllers;
using GSB.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;


namespace GSB
{
    public static class Session
    {
        public static Medecin MedecinConnecte { get; set; }
    }

    public partial class se_connecter : Form
    {
        private readonly Controller _controller;

        public se_connecter()
        {
            InitializeComponent();
            _controller = new Controller();
        }

        private void link_label_inscription_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var page = new inscription();
            page.Show();
            this.Hide();
        }

        private void button_se_connecter_Click(object sender, EventArgs e)
        {
            var utilisateur = this.text_box_utilisateur_connection.Text;
            var mdp = this.text_box_mdp_connection.Text;

            List<Medecin> medecins = _controller.ObtenirTousLesLesMedecins();
            foreach (Medecin medecin in medecins)
            {
                if (medecin.email == utilisateur && medecin.mdp == mdp)
                {
                    Session.MedecinConnecte = medecin;
                    var page = new Recherche_patient();
                    page.Show();
                    this.Hide();
                    return;
                }
            }
            MessageBox.Show("Le mail ou le mot de passe est faux !");



        }

        
    }
}
