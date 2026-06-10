using System;
using System.Collections.Generic;
using System.Text;

namespace GSB.Models
{
    internal class Prescription
    {
        private Medicament medicament;
        private int posologie;
        private int duree;

        public Medicament get_medicament() { return medicament; }
        public int get_posologie() { return posologie; }
        public int get_duree() { return duree; }

        public void set_medicament(Medicament nouv_medicament) { this.medicament = nouv_medicament; }
        public void set_posologie(int nouv_posologie) { this.posologie = nouv_posologie; }
        public void set_duree(int nouv_duree) { this.duree = nouv_duree; }

        public Prescription(Medicament medicament, int posologie, int duree)
        {
            this.medicament = medicament;
            this.posologie = posologie;
            this.duree = duree;
        }
    }
}
