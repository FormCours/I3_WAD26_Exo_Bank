using System.Numerics;

namespace BankCorrection.Entities;

internal class Courant
{
    public string Numero { get; set; }


    // Decimal car plus précis
    public decimal Solde { 
        get; 
        // Je rajoute 50€ à mon solde de 100€ 
        // solde += 50; (solde = solde + 50)
        // il va prendre le résultat du calcule solde += 50 (résultat : 150)
        // il va ensuite aller dans le set 
        //..
        private set
        {
            // value = 150
            // va être comparé avec notre ligne de crédit
            if(value < LigneCredit)
            {
                throw new Exception("Le solde ne peut être en-dessous de la ligne de crédit");
            }

            field = value;
        }
    }

    // On a deux choix
    // quand on affecte une valeur à ligne de crédit 
    // on donne un montant positif (ex : 10 000)
    // A chaque fois qu'on compare on doit faire  solde < -LigneCredit


    // on donne un montant négatif 
    // valeur négatif (ex : -10 000)
    // a chaque fois qu'on compare on doit juste faire solde < LigneCredit
    public decimal LigneCredit { 
        get;
        set
        {
            // Pas conseillé 
            // le dev ne sait pas qu'il a coder quelque chose de faux 
            // la règle n'est pas explicite car jamais dite
            // et si le if ou autre change
            // tout les endroits du code ou je rajoute une ligne de crédit positif
            // va crée une erreur invisible
            //if(field > 0)
            //{
            //    field = -value;
            //} else
            //{
            //    field = value;
            //}

            // Value => nouvel valeur
            // Field => Valeur d'avant la nouvel valeur
            if (value > 0)
            {
                throw new Exception("une ligne de crédit est négatif ou égale à 0");
            }

            field = value;
        }
    }

    public Personne Titulaire { get; set; }

    public static decimal operator +(Courant courantA, Courant courantB)
    {
        decimal soldeA = courantA.Solde > 0 ? courantA.Solde : 0;
        decimal soldeB = courantB.Solde > 0 ? courantB.Solde : 0;

        return soldeA + soldeB;
    }

    public static decimal operator+(decimal total, Courant courant)
    {
        decimal solde = courant.Solde > 0 ? courant.Solde : 0;

        return total + solde;
    }


    // Si l'utilisateur à un solde de 100€
    // il veut retirer 50€
    public void Retrait(decimal montant)
    {
        // Je dois regarder que l'utilisateur retire pas -50€
        // Car un calcule avec deux négatif donne du positif
        // - et - = +
        // ça voudrait dire que le solde qui est de 100€
        // j'applique : 100 - (-50)
        // ça va devenir 100 + 50
        // et donc le resultat sera 150 alors qu'il à retirer de l'argent
        // et non rajouter de l'argent
        if(montant < 0)
        {
            throw new Exception($"Le montant suivant {montant} ne peux pas être strictement plus petit que 0");
        }

        // Je fais un calcule sur le retrait effectué
        // je regarde mon solde - le retrait que je veux est égale 
        // à quel résultat
        decimal resultat = Solde - montant;

        // si le resultat du solde moin ce que je retire
        // est en dessosu de ma ligne de credit
        // je n'autorise pas le retrait
        if(resultat < LigneCredit)
        {
            throw new Exception
                ($"Votre retrait de {montant} dépasse votre ligne de Credit qui est de {LigneCredit}");
        }

        Solde -= montant;
    }

    public void Depot(decimal montant)
    {
        if(montant < 0)
        {
            throw new Exception("Le montant doit être supérieur à 0");
        }

        // Solde = 100€
        // Je veux deposé = -50€
        // Solde = solde +(-50)€
        // - et + = -
        // donc je retire l'argent du Solde alors que je devais rajouter
        Solde += montant;
    }
}
