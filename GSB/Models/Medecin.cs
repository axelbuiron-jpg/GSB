using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;



namespace GSB.Models
{
    public class Medecin : Person
    {
        public int Id { get; set; }
        public string specialite { get; set; }
        public string num_rpps { get; set; }
        public string email { get; set; }
        public string mdp { get; set; }


        public Medecin(string nom, string prenom, DateTime date_de_naissance, string num_rpps, string specialite, string email, string mdp)
            : base(nom, prenom, date_de_naissance)
        {
            this.Nom=nom;
            this.Prenom=prenom;
            this.DateDeNaissance=date_de_naissance;
            this.specialite = specialite;
            this.num_rpps = num_rpps;
            this.email = email;
            this.mdp = mdp;
        }
    }
}
