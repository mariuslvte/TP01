using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassDepartement
{
    /// <summary>
    /// 
    /// </summary>
    public class Departement
    {
        // attributs privés
        #region attributs privés
        private string numero;
        private string nom;
        private double superficie; // en km²
        private double population; // en milliers d'habitants
        private string region;
        #endregion

        public Departement(string unNumero, string unNom, double uneSuperficie, double unePopulation, string uneRegion)
        {
            this.numero = unNumero;
            this.nom = unNom;
            this.superficie = uneSuperficie;
            this.population = unePopulation;
            this.region = uneRegion;
        }
        public void Afficher()
        {
            Console.WriteLine($"{this.numero}\t{this.nom}\t{this.superficie} \t{this.population}\t{this.region}");
        }

        public double CalculerDensite()
        {
            double densite;
            densite = this.population * 1000 / this.superficie;
            return densite;
        }

        public string GetNumero()
        {
            return this.numero;
        }

        public string GetNom()
        {
            return this.nom;
        }
        public string SetNom()
        {
            return this.nom;
        }
    }
}
