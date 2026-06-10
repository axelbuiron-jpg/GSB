using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSB.Models
{
    public class Patient : Person
    {
        public int Id { get; set; }
        public string num_secu { get; set; }
        public decimal Poids { get; set; }
        public int Taille { get; set; }
        public bool Sexe { get; set; }

        public Patient(string nom, string prenom, DateTime date_de_naissance, string num_secu, decimal poids, int taille, bool sexe)
            : base(nom, prenom, date_de_naissance)
        {
            this.Nom= nom;
            this.Prenom = prenom;
            this.DateDeNaissance= date_de_naissance;
            this.num_secu = num_secu;
            this.Poids = poids;
            this.Taille = taille;
            this.Sexe = sexe;
        }
    }
}
