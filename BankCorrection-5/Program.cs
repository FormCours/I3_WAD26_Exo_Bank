//using BankCorrection.Entities;
//using BankCorrection_4.Entities;

//Banque banque = new();

//Personne marcela = new()
//{
//    Prenom = "Marcela",
//    Nom = "Bubulette",
//    DateNaissance = new DateTime(1999, 9, 4)
//};

//Courant marcelaCourant = new()
//{
//    // D'abord les propriétés qui sont propre à la classe Courant
//    LigneCredit = -10_000,

//    // Ensuite les propriétés que la classe Courant hérite de la classe Compte (le parent)
//    Numero = "BE97 111 222 333",
//    Solde = 500,
//    Titulaire = marcela
//};

//Epargne marcelaEpargne = new()
//{
//    DernierRetrait = null
//};


//marcelaCourant.Retrait(250);

//Console.WriteLine($"Solde : {marcelaCourant.Solde}");


//marcelaEpargne.Retrait(250);