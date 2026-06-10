
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSB.Models
{
    public class Person
    {
        public string Prenom { get; set; }
        public string Nom { get; set; }
        public DateTime DateDeNaissance { get; set; }

        public Person(string prenom, string nom, DateTime date_de_naissance)
        {
            Prenom = prenom;
            Nom = nom;
            DateDeNaissance = date_de_naissance;
        }
    }
}
