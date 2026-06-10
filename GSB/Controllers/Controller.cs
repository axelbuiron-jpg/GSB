using GSB.DataAccess;
using GSB.Models;
using iTextSharp.text.pdf.parser;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;


namespace GSB.Controllers
{
    internal class Controller
    {
        public List<Patient> ObtenirTousLesPatients()
        {
            List<Patient> patients = new List<Patient>();
            string sql = "SELECT numPatient, nom, prenom, " +
            " dateNaissance, numeroSecu, poids, taille, sexe " +
            "FROM PATIENT " +
            "ORDER BY nom, prenom";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Patient p = new Patient(
                    lecteur.GetString("nom"),
                    lecteur.GetString("prenom"),
                    lecteur.GetDateTime("dateNaissance"),
                    lecteur.GetString("numeroSecu"),
                    lecteur.GetDecimal("poids"),
                    lecteur.GetInt16("taille"),
                    lecteur.GetBoolean("sexe")

                    );
                    p.Id = lecteur.GetInt32("numPatient");
                    patients.Add(p);
                }
            }
            return patients;
        }

        public List<Medecin> ObtenirTousLesLesMedecins()
        {
            List<Medecin> medecins = new List<Medecin>();
            string sql = "SELECT numMedecin, nom, prenom, dateNaissance, numeroRPPS, specialite, email, motDePasse FROM MEDECIN ";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Medecin m = new Medecin(
                    lecteur.GetString("nom"),
                    lecteur.GetString("prenom"),
                    lecteur.GetDateTime("dateNaissance"),
                    lecteur.GetString("numeroRPPS"),
                    lecteur.GetString("specialite"),
                    lecteur.GetString("email"),
                    lecteur.GetString("motDePasse")
                    );
                    m.Id = lecteur.GetInt32("numMedecin");
                    medecins.Add(m);
                }
            }

            return medecins;
        }

        public List<Medicament> ObtenirTousLesMedicaments()
        {
            List<Medicament> medicaments = new List<Medicament>();
            string sql = "SELECT codeMedicament, nom, dosage FROM MEDICAMENT ";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Medicament medic = new Medicament(
                    lecteur.GetInt32("codeMedicament"),
                    lecteur.GetString("nom"),
                    lecteur.GetString("dosage")
                    );
                    medicaments.Add(medic);
                }
            }

            return medicaments;
        }

        public List<Patient> RechercherParNom(string mot_cle)
        {
            List<Patient> patients = new List<Patient>();
            string sql = "SELECT numPatient, nom, prenom, dateNaissance, numeroSecu, poids, taille, sexe "
            + "FROM PATIENT "
            + "WHERE nom LIKE @mot_cle "
            + "ORDER BY nom, prenom";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@mot_cle", "%" + mot_cle + "%");
                using (MySqlDataReader lecteur = cmd.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        Patient p = new Patient(
                        lecteur.GetString("nom"),
                        lecteur.GetString("prenom"),
                        lecteur.GetDateTime("dateNaissance"),
                        lecteur.GetString("numeroSecu"),
                        lecteur.GetDecimal("poids"),
                        lecteur.GetInt16("taille"),
                        lecteur.GetBoolean("sexe")
                        );
                        p.Id = lecteur.GetInt32("numPatient");
                        patients.Add(p);
                    }
                }
            }
            return patients;
        }


        public List<Ordonnance> ObtenirToutesLesOrdonnances()
        {
            List<Ordonnance> ordonnances = new List<Ordonnance>();
            string sql = "SELECT numOrdonnance, dateEmission, numMedecin, numPatient, nom_ordonnance FROM ORDONNANCE ";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Ordonnance ordo = new Ordonnance(
                    lecteur.GetInt32("numOrdonnance"),
                    lecteur.GetString("dateEmission"),
                    lecteur.GetInt32("numMedecin"),
                    lecteur.GetInt32("numPatient"),
                    lecteur.GetString("nom_ordonnance")
                    );
                    ordonnances.Add(ordo);
                }
            }

            return ordonnances;
        }

        public void SupprimerPatient(Patient patient)
        {
            string sql = "DELETE FROM PATIENT WHERE numPatient= @id";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@id", patient.Id);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Le patient à bien été supprimer!");
        }

        public void CreerOrdonnance(Medecin medecin, Patient patient, string titre, List<List<string>> liste_medicament)
        {
            string sql = "INSERT INTO ORDONNANCE( dateEmission, numMedecin, numPatient, nom_ordonnance) VALUES (@dateEmission, @numMedecin, @numPatient, @nom_ordonnance)";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@dateEmission", DateTime.Now.ToString("dd-MM-yyyy"));
                cmd.Parameters.AddWithValue("@numMedecin", medecin.Id);
                cmd.Parameters.AddWithValue("@numPatient", patient.Id);
                cmd.Parameters.AddWithValue("@nom_ordonnance", titre + ".pdf");

                cmd.ExecuteNonQuery();
            }

            List<Ordonnance> ordonnances = ObtenirToutesLesOrdonnances();
            List<Medicament> medicaments = ObtenirTousLesMedicaments();
            int id_medic = 0;

            foreach(Ordonnance ordonnance in ordonnances)
            {
                if(ordonnance.nom == titre + ".pdf")
                {
                    foreach(List<string> medic in liste_medicament)
                    {
                        foreach(Medicament medic_2 in medicaments)
                        {
                            MessageBox.Show($"{medic_2.nom_medic} {medic_2.dosage} = {medic[0]}");
                            if ($"{medic_2.nom_medic} {medic_2.dosage}" == medic[0])
                            {
                                id_medic = medic_2.Id;
                            }
                        }


                        string sql_2 = "INSERT INTO CONTENIR( numOrdonnance, codeMedicament, posologie, dureeJours) VALUES (@numOrdonnance, @codeMedicament, @posologie, @dureeJours)";

                        using (MySqlConnection cnx = DbConnexion.Ouvrir())
                        using (MySqlCommand cmd = new MySqlCommand(sql_2, cnx))
                        {
                            cmd.Parameters.AddWithValue("@numOrdonnance", ordonnance.Id);
                            cmd.Parameters.AddWithValue("@codeMedicament", id_medic);
                            cmd.Parameters.AddWithValue("@posologie", medic[1]);
                            cmd.Parameters.AddWithValue("@dureeJours", medic[2]);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        public void CreerPatient(string nom, string prenom, DateTime date_de_naissance, string num_secu, int poids, int taille, bool sexe)
        {
            string sql = "INSERT INTO PATIENT( nom, prenom, dateNaissance, numeroSecu, poids, taille, sexe) VALUES (@nom,@prenom,@date_de_naissance,@num_secu,@poids,@taille,@sexe)";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@date_de_naissance", date_de_naissance);
                cmd.Parameters.AddWithValue("@num_secu", num_secu);
                cmd.Parameters.AddWithValue("@poids", poids);
                cmd.Parameters.AddWithValue("@taille", taille);
                cmd.Parameters.AddWithValue("@sexe", sexe);

                cmd.ExecuteNonQuery();
            }
        }

        public void CreerMedecin(string nom, string prenom, DateTime date_de_naissance, string num_rpps, string specialite, string email, string mdp)
        {
            string sql = "INSERT INTO MEDECIN( nom, prenom, dateNaissance, numeroRPPS, specialite, email, motDePasse)" +
                    "VALUES (@nom,@prenom,@date_de_naissance,@num_rpps,@specialite,@email,@mdp)";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@date_de_naissance", date_de_naissance);
                cmd.Parameters.AddWithValue("@num_rpps", num_rpps);
                cmd.Parameters.AddWithValue("@specialite", specialite);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@mdp", mdp);

                cmd.ExecuteNonQuery();
            }
        }

        public void ModifierPatient(string nom, string prenom, DateTime date_de_naissance,string num_secu, int poids, int taille, bool sexe, Patient patient_recue)
        {
            string sql = "UPDATE PATIENT SET nom=@nom, prenom=@prenom, dateNaissance=@date_de_naissance," +
                "numeroSecu=@num_secu, poids=@poids, taille=@taille, sexe=@sexe " +
                "WHERE nom=@nom_de_base AND prenom=@prenom_de_base";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@date_de_naissance", date_de_naissance);
                cmd.Parameters.AddWithValue("@num_secu", num_secu);
                cmd.Parameters.AddWithValue("@poids", poids);
                cmd.Parameters.AddWithValue("@taille", taille);
                cmd.Parameters.AddWithValue("@sexe", sexe);

                cmd.Parameters.AddWithValue("@nom_de_base", patient_recue.Nom);
                cmd.Parameters.AddWithValue("@prenom_de_base", patient_recue.Prenom);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Allergie> ObtenirToutesLesAllergies()
        {
            List<Allergie> allergies = new List<Allergie>();
            string sql = "SELECT codeAllergie, libelle FROM ALLERGIE ";
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Allergie aller = new Allergie(
                    lecteur.GetInt32("codeAllergie"),
                    lecteur.GetString("libelle")

                    );
                    allergies.Add(aller);
                }
            }

            return allergies;
        }

    }
}

