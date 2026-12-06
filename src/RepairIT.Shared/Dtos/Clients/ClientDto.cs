namespace RepairIT.Shared.Dtos.Clients;

/// <summary>Représentation d'un client renvoyée par l'API clients.</summary>
public record ClientDto(
    int Id,
    string Nom,
    string Prenom,
    string Telephone,
    string AdressePostale,
    string Email,
    DateTime DateCreation);
