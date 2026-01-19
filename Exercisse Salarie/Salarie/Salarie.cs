using System;
using System.Collections.Generic;
using System.Text;

namespace Exercisse_Salarie.Salarie
{
    internal class Salarie
    {
        public int matricule;
        public string service;
        public string name;
        public string categorie;
        public double salaire;

        public Salarie(int matricule, string service, string name, double salaire, string categorie)
        {
            this.matricule = matricule;
            this.service = service;
            this.name = name;
            this.salaire = salaire;
            this.categorie = categorie;
        }
        public Salarie()
        {
            this.matricule = 000;
            this.service = "service par defaut";
            this.name = "nom par defaut";
            this.categorie = "categorie par defaut";
            this.salaire = 2000;
        }
        //Methode
        public void DetailEmploye()
        {
            Console.WriteLine($"le salarie : {this.name} matricule numero : {this.matricule} de categorie : " +
                $"{this.categorie} apartenant au service : {this.service} ayant un salaire de : {this.salaire}");


        }
    }   
}
