using BankCorrection.Entities;
namespace BankCorrection_4.Entities;

internal class Compte
{
    public string Numero { get; set; }

    public decimal Solde { get; protected set; }

    public Personne Titulaire { get; set; }

    public void Depot(decimal montant)
    {
        if(montant < 0)
        {
            throw new Exception("le montant que vous voulez déposer est négatif ce qui est interdit");
        }

        Solde += montant;
    }

    // virtual 
    // permet la redéfinition des méthode dans les classes enfant
    public virtual void Retrait(decimal montant)
    {
        if (montant < 0)
        {
            throw new Exception("le montant que vous voulez retiré est négatif ce qui est interdit");
        }

        // 500 
        // 500 => 250
        // car 500 - 250 = 250
        Solde -= montant;
    }
}
