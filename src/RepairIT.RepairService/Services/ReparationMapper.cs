using RepairIT.Shared.Dtos.Reparations;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

/// <summary>Conversions entre l'entité <see cref="Reparation"/> et ses DTO.</summary>
public static class ReparationMapper
{
    public static ReparationDto VersDto(this Reparation r) => new(
        r.Id, r.DateDepot, r.DateCloture, r.Statut, r.TypeReparation, r.Montant,
        r.Description, r.EstArchivee, r.ClientId, r.OrdinateurId, r.UtilisateurId);

    public static Reparation VersEntite(this ReparationSaisieDto saisie, DateTime dateDepot) => new()
    {
        ClientId = saisie.ClientId,
        OrdinateurId = saisie.OrdinateurId,
        UtilisateurId = saisie.UtilisateurId,
        TypeReparation = saisie.TypeReparation,
        Montant = saisie.MontantEstime,
        Description = string.IsNullOrWhiteSpace(saisie.Description) ? null : saisie.Description.Trim(),
        Statut = StatutReparation.EnAttente,
        DateDepot = dateDepot
    };
}
