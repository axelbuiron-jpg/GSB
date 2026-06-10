using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GSB.Models
{
    internal class Medicament
    {
        public int Id {  get; set; }
        public string nom_medic { get; set; }
        public string dosage { get; set; }

        public Medicament(int Id ,string nom_medic, string dosage)
        {
            this.Id = Id;
            this.nom_medic = nom_medic;
            this.dosage = dosage;
        }
    }
}
