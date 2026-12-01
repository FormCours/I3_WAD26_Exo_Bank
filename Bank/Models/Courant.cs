using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Models;

public class Courant
{
    public string Numero { get; set; }

    public decimal LigneCredit { get; set; }

    public decimal Solde
    {
        get;
        private set
        {
            if (value < LigneCredit)
            {
                throw new Exception("Solde pas en dessous de ligne crédit"); 
            }

            field = value;
        }
    }

    public Personne Titulaire { get; set; }
}
