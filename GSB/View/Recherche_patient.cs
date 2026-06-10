using GSB.Controllers;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GSB
{
    public partial class Recherche_patient : Form
    {

        private readonly Controller _controller;
        public Recherche_patient()
        {
            InitializeComponent();
            _controller = new Controller();
            liste_patient();
            combo_box_recherche_patient.DropDown += combo_box_recherche_patient_DropDown;
        }

        private void button_nouveau_patient_Click(object sender, EventArgs e)
        {
            var page = new Creation_patient();
            page.Show();
            this.Hide();
        }

        private void button_modifier_Click(object sender, EventArgs e)
        {
            bool patient_trouver = false;
            string nom_patient = this.combo_box_recherche_patient.Text;
            List<Patient> liste_patient = _controller.ObtenirTousLesPatients();
            foreach (Patient pat in liste_patient)
            {
                if (nom_patient == pat.Nom + " " + pat.Prenom)
                {
                    patient_trouver = true;
                    var page = new Modification_patient(pat);
                    page.Show();
                    this.Hide();
                }
            }
            if (patient_trouver == false)
            {
                MessageBox.Show("Vous n'avez pas selectionné de patient !");
            }

        }

        private void button_ordonance_creer_Click(object sender, EventArgs e)
        {
            string nom_patient = this.combo_box_recherche_patient.Text;
            List<Patient> liste_patient = _controller.ObtenirTousLesPatients();
            foreach (Patient pat in liste_patient)
            {
                if (nom_patient == pat.Nom + " " + pat.Prenom)
                {
                    var page = new Creation_ordonnance(pat);
                    page.Show();
                    this.Hide();
                    return;
                }
            }
            MessageBox.Show("Vous n'avez pas selectionné de patient !");
        }

        private void liste_patient()
        {
            try
            {
                List<Patient> patients = _controller.ObtenirTousLesPatients();
                foreach (Patient pat in patients)
                {
                    combo_box_recherche_patient.Items.Add(pat.Nom + " " + pat.Prenom);

                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                "Impossible de charger les patients :\n" + ex.Message,
                "Erreur base de données",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }


        private void combo_box_recherche_patient_SelectedIndexChanged(object sender, EventArgs e)
        {
            data_grid_view_recherche.DataSource = null;
            data_grid_view_recherche.Rows.Clear();
            data_grid_view_recherche.Columns.Clear();

            data_grid_view_recherche.Columns.Add("NomOrdo", "Ordonnance");
            data_grid_view_recherche.Columns["NomOrdo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            List<Patient> patients = _controller.ObtenirTousLesPatients();
            var nom_patient = combo_box_recherche_patient.Text;
            List<Ordonnance> liste_ordo = _controller.ObtenirToutesLesOrdonnances();
            foreach (var pat in patients)
            {
                if ((pat.Nom + " " + pat.Prenom) == nom_patient)
                {
                    text_box_recherche_nom.Text = pat.Nom;
                    text_box_recherche_prenom.Text = pat.Prenom;
                    text_box_recherche_num_secu.Text = pat.num_secu;
                    date_timer_picker_recherche_date_de_naissance.Value = pat.DateDeNaissance;
                    numeric_up_down_recherche_poids.Value = pat.Poids;
                    text_box_recherche_taille.Text = pat.Taille.ToString();
                    if (pat.Sexe == true)
                    {
                        text_box_sexe.Text = "Homme";
                    }
                    else
                    {
                        text_box_sexe.Text = "Femme";
                    }
                    foreach (Ordonnance ordo in liste_ordo)
                    {
                        if (ordo.num_patient == pat.Id)
                        {
                            data_grid_view_recherche.Rows.Add(ordo.nom);
                        }
                    }
                }
            }
        }

        private void combo_box_recherche_patient_DropDown(object sender, EventArgs e)
        {
            string mot_cle = this.combo_box_recherche_patient.Text;
            List<Patient> patients = _controller.RechercherParNom(mot_cle);
            combo_box_recherche_patient.Items.Clear();

            foreach (Patient pat in patients)
            {
                combo_box_recherche_patient.Items.Add(pat.Nom + " " + pat.Prenom);

            }

        }

        private void bouton_recherche_suppr_patient_Click(object sender, EventArgs e)
        {
            string nom_patient = this.combo_box_recherche_patient.Text;
            List<Patient> liste_patient = _controller.ObtenirTousLesPatients();
            List<Ordonnance> liste_ordonnances = _controller.ObtenirToutesLesOrdonnances();
            foreach (Patient pat in liste_patient)
            {
                if (nom_patient == pat.Nom + " " + pat.Prenom)
                {
                    Patient patient_a_suppr = pat;
                    foreach (Ordonnance ordo in liste_ordonnances)
                    {
                        if (ordo.num_patient == pat.Id)
                        {
                            MessageBox.Show("Le patient ne peut pas être supprimer car il a une ordonnance !");
                            return;
                        }
                        _controller.SupprimerPatient(pat);
                        return;
                    }
                }
                MessageBox.Show("Vous n'avez pas selectionné de patient !");
            }
        }

        private void bouton_recherche_ouvrir_Click(object sender, EventArgs e)
        {
            if (data_grid_view_recherche.SelectedRows.Count == 1)
            {
                string nom_pdf = data_grid_view_recherche.SelectedRows[0].Cells["NomOrdo"].Value.ToString();
                string dossier = @"C:\Users\Axel\Documents\Nexa\specialite\GSB\Ordonnances";
                string cheminComplet = Path.Combine(dossier, nom_pdf);

                if (File.Exists(cheminComplet))
                {
                    var psi = new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = cheminComplet,
                        UseShellExecute = true // OBLIGATOIRE pour ouvrir un PDF
                    };

                    System.Diagnostics.Process.Start(psi);
                }
                else
                {
                    MessageBox.Show("Le fichier PDF est introuvable : " + cheminComplet);
                }
            }
            else
            {
                MessageBox.Show("Aucune ordonnance de selectionné ou plusieurs !");
            }
        }
    }
}