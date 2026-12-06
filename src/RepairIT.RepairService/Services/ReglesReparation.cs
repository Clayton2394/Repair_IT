using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

/// <summary>
/// Règles métier du cycle de vie d'une réparation :
/// EnAttente → Diagnostic → EnCours → (clôture) Termine → Livre, avec Annule possible avant la clôture.
/// Chaque méthode lève une <see cref="RegleMetierException"/> si l'action est interdite.
/// </summary>
public static class ReglesReparation
{
    private static readonly StatutReparation[] StatutsAvantCloture =
        [StatutReparation.EnAttente, StatutReparation.Diagnostic, StatutReparation.EnCours];

    public static void VerifierChangementStatut(Reparation reparation, StatutReparation nouveauStatut)
    {
        VerifierNonArchivee(reparation);

        if (nouveauStatut == StatutReparation.Termine)
            throw new RegleMetierException("Le statut « Terminé » s'obtient en clôturant la réparation.");

        if (nouveauStatut == StatutReparation.Livre && reparation.Statut != StatutReparation.Termine)
            throw new RegleMetierException("Seule une réparation terminée peut être livrée.");

        if (reparation.Statut == StatutReparation.Annule)
            throw new RegleMetierException("Une réparation annulée ne peut plus changer de statut.");

        var retourEnArriere = reparation.EstCloturee && StatutsAvantCloture.Contains(nouveauStatut);
        if (retourEnArriere || (reparation.EstCloturee && nouveauStatut == StatutReparation.Annule))
            throw new RegleMetierException("Une réparation clôturée ne peut pas revenir en arrière ni être annulée.");
    }

    public static void VerifierCloture(Reparation reparation)
    {
        VerifierNonArchivee(reparation);

        if (reparation.Statut == StatutReparation.Annule)
            throw new RegleMetierException("Impossible de clôturer une réparation annulée.");

        if (reparation.EstCloturee)
            throw new RegleMetierException("Cette réparation est déjà clôturée.");
    }

    public static void VerifierArchivage(Reparation reparation)
    {
        VerifierNonArchivee(reparation);

        if (!reparation.EstCloturee && reparation.Statut != StatutReparation.Annule)
            throw new RegleMetierException("Seule une réparation clôturée ou annulée peut être archivée.");
    }

    private static void VerifierNonArchivee(Reparation reparation)
    {
        if (reparation.EstArchivee)
            throw new RegleMetierException("Cette réparation est archivée et ne peut plus être modifiée.");
    }
}
