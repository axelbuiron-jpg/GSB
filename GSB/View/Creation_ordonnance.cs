using GSB.Controllers;
using GSB.DataAccess;
using GSB.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Text;
using System.Windows.Forms;

namespace GSB
{
    public partial class Creation_ordonnance : Form
    {
        private readonly Controller _controller;
        private Patient patient_recue;
        public List<List<string>> liste_medicament_ordonnance = new List<List<string>>();
        public Creation_ordonnance(Patient patient)
        {
            patient_recue = patient;
            InitializeComponent();
            _controller = new Controller();
            liste_medicament();
        }

        private void button_ordonance_valider_Click(object sender, EventArgs e)
        {
            var nom_medic = this.combo_box_ordonance_medicament.Text;
            var frequence = this.numeric_up_down_ordonance_frequence.Text;
            var unite_frequence = this.combo_box_ordonance_frequence.Text;
            var duree = this.numeric_up_down_ordonance_date_limite.Text;
            var unite_duree = this.combo_box_ordonance_date_limite.Text;

            List<string> list_du_medic = [nom_medic, frequence + " fois par " + unite_frequence, duree + " " + unite_duree];
            liste_medicament_ordonnance.Add(list_du_medic);
            data_grid_view_ordonance.Rows.Clear();
            foreach (var m in liste_medicament_ordonnance)
            {
                data_grid_view_ordonance.Rows.Add(m[0], m[1], m[2]);
            }

            this.combo_box_ordonance_medicament.SelectedIndex = -1;
            this.combo_box_ordonance_frequence.SelectedIndex = -1;
            this.combo_box_ordonance_date_limite.SelectedIndex = -1;
            this.numeric_up_down_ordonance_date_limite.Value = 0;
            this.numeric_up_down_ordonance_frequence.Value = 0;
        }

        private void button_ordonance_generer_Click(object sender, EventArgs e)
        {
            Medecin medecin = Session.MedecinConnecte;
            Patient patient = this.patient_recue;
            string titre = $"{patient.Nom}_{patient.Prenom}_{DateTime.Now:dd-MM-yyyy_HH-mm}";
            string dossier = @"C:\Users\Axel\Documents\Nexa\specialite\GSB\Ordonnances";
            string cheminComplet = Path.Combine(dossier, titre + ".pdf");

            StringBuilder sb = new StringBuilder();

            foreach (var medic in liste_medicament_ordonnance)
            {
                sb.AppendLine($"{medic[0]}");
                sb.AppendLine($"{medic[1]}");
                sb.AppendLine($"{medic[2]}");
                sb.AppendLine();
            }

            string texte_liste_medicaments = sb.ToString();

            string contenu = $@"
──────────────────────────────────────────────
                    ORDONNANCE MÉDICALE
──────────────────────────────────────────────

Médecin :
Dr {medecin.Nom} {medecin.Prenom}
Adresse : {medecin.email}

──────────────────────────────────────────────

Patient :
{patient.Nom} {patient.Prenom}
Date de naissance : {patient.DateDeNaissance:dd/MM/yyyy}

Date : {DateTime.Now:dd/MM/yyyy}
Heure : {DateTime.Now:HH:mm}

──────────────────────────────────────────────

Traitement prescrit :
{texte_liste_medicaments}

──────────────────────────────────────────────

Signature du médecin :

______________________________
";
            iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4);
            PdfWriter.GetInstance(doc, new FileStream(cheminComplet, FileMode.Create));

            doc.Open();
            doc.Add(new Paragraph(contenu));
            doc.Close();


            var page = new Recherche_patient();
            page.Show();
            this.Hide();

            _controller.CreerOrdonnance(medecin, patient, titre, liste_medicament_ordonnance);
        }

        private void liste_medicament()
        {
            try
            {
                List<Medicament> medicaments = _controller.ObtenirTousLesMedicaments();
                foreach (Medicament medic in medicaments)
                {
                    combo_box_ordonance_medicament.Items.Add(medic.nom_medic + " " + medic.dosage);

                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                "Impossible de charger les medicaments :\n" + ex.Message,
                "Erreur base de données",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void button_creation_ordonance_retour_Click(object sender, EventArgs e)
        {
            var page = new Recherche_patient();
            page.Show();
            this.Hide();
        }

    }
}
