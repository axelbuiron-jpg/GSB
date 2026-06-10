using GSB.DataAccess;
using GSB.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GSB.Controllers;


namespace GSB
{
    public partial class Creation_patient : Form
    {
        private readonly Controller _controller;
        public Creation_patient()
        {
            InitializeComponent();
            _controller = new Controller();
        }

        private void button_creation_creer_Click(object sender, EventArgs e)
        {

            string nom = this.text_box_creation_nom.Text;
            string prenom = this.text_box_creation_prenom.Text;
            DateTime date_de_naissance = this.date_timer_picker_creation_date_de_naissance.Value;
            int poids = int.Parse(this.numeric_up_down_creation_poids.Text);
            int taille = int.Parse(this.numeric_up_down_creation_taille.Text);
            string pathologie = this.text_box_creation_num_secu.Text;
            string num_secu = this.text_box_creation_num_secu.Text;
            bool sexe = true;
            if (combo_box_creation_sexe.Text == "Homme")
            {
                sexe = true;
            }
            else
            {
                sexe = false;
            }


            
            if (nom!="" && prenom != "")
            {
                if(num_secu.Length==13)
                {
                    _controller.CreerPatient(nom, prenom, date_de_naissance, num_secu, poids, taille, sexe);


                    var page = new Recherche_patient();
                    page.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Le numéro de sécurité social est incorect !!!");
                }
            }
            else
            {
                MessageBox.Show("Vous n'avez pas remplie le nom ou le prenom !!!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var page = new Recherche_patient();
            page.Show();
            this.Hide();
        }
    }
}
