using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos.Reparations;

/// <summary>Représentation d'une réparation renvoyée par l'API réparations.</summary>
public record ReparationDto(
    int Id,
    DateTime DateDepot,
    DateTime? DateCloture,
    StatutReparation Statut,
    TypeReparation TypeReparation,
    decimal Montant,
    string? Description,
    bool EstArchivee,
    int ClientId,
    int OrdinateurId,
    int UtilisateurId);
