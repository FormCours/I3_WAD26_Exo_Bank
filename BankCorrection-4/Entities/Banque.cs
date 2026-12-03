namespace BankCorrection.Entities;

internal class Banque
{
    public string Nom { get; set; }


    // Ici je demande un dictionnary mais il n'est toujours pas crée
    // si je veux le crée directement
    //sinon si je ne met pas le new()
    //je devrais toujours faire Courants = new Dictionnary<string, int>
    public Dictionary<string, Courant> Courants {get; set; } = new();

    // This est un mot clée
    // pour accéder à notre contexte actuel
    // notre context actuel c'est une Banque
    // donc this = Banque
    public Courant? this[string key]
    {
        get
        {
            Courants.TryGetValue(key, out Courant? courant);
            return courant;
        }
    }

    // Elle sert à ajouté un compte courant à la banque
    // si un nouveau client crée son compte courant
    // il faut le rajouter dans notre dictionnaire de compte courant
    // en gros le rajouter à la banque
    public void Ajouter(Courant compte)
    {
        // comme on est à l'intérieur de notre classe
        // on utilise pas un nom de variable 
        // mais direct this = Banque
        //                       Banque[compte.Numero]
        Courant? compteCourant = this[compte.Numero];

        if(compteCourant is not null)
        {
            throw new Exception("Compte courant avec ce numéro de compte déjà existant");
        }

        // Pas dans ELSE  CAR le throw exception arrête le run du code
        //  Courants[compte.Numero] = compte
        Courants.Add(compte.Numero, compte);
    }

    public void Supprimer(string numeroCompte)
    {
        Courant? compteCourant = this[numeroCompte];
        if(compteCourant is null)
        {
            throw new Exception("Le numéro de compte n'existe pas");
        }

        Courants.Remove(numeroCompte);
    }

    public decimal AvoirDesComptes(Personne titulaire)
    {
        decimal soldeTotal = 0;

        foreach (Courant courant in Courants.Values)
        {
            // ! attention
            // je comapre deux objet complexe 
            // je veux que vous analysiez la réaction de C# par apport a ça
            // référence valeur ?...
            if(courant.Titulaire == titulaire)
            {
                // soldeTotal = soldeTotal + courant.Solde
                // decimal += decimal + decimal
                // decimal  = decimal + courant  
                soldeTotal += courant;
            }
        }

        return soldeTotal;
    }

}
