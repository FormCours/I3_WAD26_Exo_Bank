namespace BankCorrection_4.Entities;

internal class Epargne : Compte
{

    // suffisament parlant
    // pourquoi ?
    // car il y'a le DateTime
    public DateTime? DernierRetrait { get; private set; }

    public override void Retrait(decimal montant)
    {
        decimal result = Solde - montant;

        if(result < 0)
        {
            throw new Exception("Le résultat de votre retrait est inférieur à 0 ce qui est interdit");
        }

        DernierRetrait = DateTime.UtcNow;

        base.Retrait(montant);

    }

}
