

using BankCorrection.Entities;


try
{
    Banque banque = new()
    {
        Nom = "AwaBank",
    };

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


    Personne maria = new()
    {
        Prenom = "Maria",
        Nom = "Bertaz",
        DateNaissance = new DateTime(1999, 9, 4),
    };


    Courant courantMaria = new()
    {
        Numero = "BE87 1561561516",
        LigneCredit = -1500,
        // Les deux seules manière possible car solde est en private set
        // constructeur
        // via une méthode
        //Solde = 15_000,
        Titulaire = maria
    };

    banque.Ajouter(courantRobert);

    // J'ai bypass mes conditions crée pour évité des erreurs
    // et j'aurais pus rajouter un compte dans mon dictionnary
    // C#à envoyer une erreur de base mais ça aurais pus faire
    // crash mon application

    // solution pour éviter de rajouter un élément dans votre dictionnary
    // sans passer par la méthode qu'on a crée
    // mettre le get en private
    //banque.Courants.Add(courantMaria.Numero, courantMaria);


    foreach (var courant in banque.Courants)
    {
        Console.WriteLine($"compte courant numéro {courant.Key}");
        Console.WriteLine($"Possédé par : {courant.Value.Titulaire.Nom}");
    }


    Console.WriteLine($"Client : {Robert.Prenom} {Robert.Nom} née en {Robert.DateNaissance}");
    Console.WriteLine($"est riche de {courantRobert.Solde} EUR");

    //courantRobert.Retrait(5000);

    // Console.WriteLine($"il y'a eu un retrait donc Robert solde : {courantRobert.Solde}");
}
catch (Exception ex)
{

    Console.WriteLine($"ERREUR : {ex.Message}");
}
