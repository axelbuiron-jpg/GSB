using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSB.Models
{
    public class Ordonnance
    {
        public int Id { get; set; }
        public string date { get; set; }
        public int num_medecin { get; set; }
        public int num_patient { get; set; }
        public string nom { get; set; }
        

        public Ordonnance(int id, string date, int num_medecin, int num_patient,string nom)
        {
            this.Id = id;
            this.num_medecin = num_medecin;
            this.num_patient =num_patient;
            this.date = date;
            this.nom = nom;
        }
    }
}