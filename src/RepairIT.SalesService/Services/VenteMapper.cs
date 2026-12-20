using RepairIT.Shared.Dtos.Ventes;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

/// <summary>Conversions entre l'entité <see cref="Vente"/> et ses DTO.</summary>
public static class VenteMapper
{
    public static VenteDto VersDto(this Vente v) => new(
        v.Id, v.DateVente, v.ClientId, v.UtilisateurId, v.OrdinateurId,
        v.Marque, v.Modele, v.Quantite, v.PrixUnitaire, v.Montant);

    /// <summary>Crée la vente à partir de la saisie : date fournie, montant = quantité × prix unitaire.</summary>
    public static Vente VersEntite(this VenteSaisieDto saisie, DateTime dateVente) => new()
    {
        DateVente = dateVente,
        ClientId = saisie.ClientId,
        UtilisateurId = saisie.UtilisateurId,
        OrdinateurId = saisie.OrdinateurId,
        Marque = saisie.Marque.Trim(),
        Modele = saisie.Modele.Trim(),
        Quantite = saisie.Quantite,
        PrixUnitaire = saisie.PrixUnitaire,
        Montant = CalculerMontant(saisie.Quantite, saisie.PrixUnitaire)
    };

    public static decimal CalculerMontant(int quantite, decimal prixUnitaire) =>
        Math.Round(quantite * prixUnitaire, 2, MidpointRounding.AwayFromZero);
}
