using GSB.DataAccess;
using GSB.Models;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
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
    public partial class Modification_patient : Form
    {
        public Patient patient_recue ;
        private readonly Controller _controller;
        public Modification_patient(Patient patient)
        {
            patient_recue= patient;
            _controller = new Controller();
            InitializeComponent();
            this.text_box_modification_nom.Text = patient_recue.Nom;
            this.text_box_modification_prenom.Text = patient_recue.Prenom;
            this.text_box_modification_num_secu.Text = patient_recue.num_secu;
            this.numeric_up_down_modification_poids.Value = patient_recue.Poids;
            this.numeric_up_down_modification_taille.Value = patient_recue.Taille;
            if (patient_recue.Sexe ==true)
            {
                this.combo_box_modification_sexe.Text = "Homme";
            }
            else
            {
                this.combo_box_modification_sexe.Text = "Femme";
            }
        }

        private void button_modification_modifier_Click(object sender, EventArgs e)
        {
            Modification_info_patient(patient_recue);

            var page = new Recherche_patient();
            page.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var page = new Recherche_patient();
            page.Show();
            this.Hide();
        }

        public void Modification_info_patient(Patient patient_recue)
        {
            string nom = this.text_box_modification_nom.Text;
            string prenom = this.text_box_modification_prenom.Text;
            DateTime date_de_naissance = this.date_timer_picker_modification_date_de_naissance.Value;
            string num_secu = this.text_box_modification_num_secu.Text;
            int poids = int.Parse(this.numeric_up_down_modification_poids.Text);
            int taille = int.Parse(this.numeric_up_down_modification_taille.Text);
            bool sexe = false;
            if(this.combo_box_modification_sexe.Text == "Homme")
            {
                sexe = true;
            }

            _controller.ModifierPatient(nom, prenom, date_de_naissance, num_secu, poids, taille, sexe,patient_recue);
        }
    }
}
