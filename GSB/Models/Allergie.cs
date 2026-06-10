using System;
using System.Collections.Generic;
using System.Text;

namespace GSB.Models
{
    internal class Allergie
    {
        public int Id { get; set; }
        public string nom_allergie { get; set; }

        public Allergie(int Id, string nom_allergie)
        {
            this.Id = Id;
            this.nom_allergie = nom_allergie;
        }
    }
}
