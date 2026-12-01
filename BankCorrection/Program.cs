

using BankCorrection.Entities;


try
{
    Personne Robert = new()
    {
        Prenom = "Robert",
        Nom = "Bubulle",
        DateNaissance = new DateTime(1999, 9, 4),
    };


    Courant courantRobert = new()
    {
        Numero = "BE87 1561561516",
        LigneCredit = -1500,
        // Les deux seules manière possible car solde est en private set
        // constructeur
        // via une méthode
        //Solde = 15_000,
        Titulaire = Robert
    };

    Console.WriteLine($"Client : {Robert.Prenom} {Robert.Nom} née en {Robert.DateNaissance}");
    Console.WriteLine($"est riche de {courantRobert.Solde} EUR");

    //courantRobert.Retrait(5000);

   // Console.WriteLine($"il y'a eu un retrait donc Robert solde : {courantRobert.Solde}");
}
catch (Exception ex)
{

    Console.WriteLine($"ERREUR : {ex.Message}");
}
