using RepairIT.Shared.Dtos.Clients;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Services;

/// <summary>Conversions entre l'entité <see cref="Client"/> et ses DTO.</summary>
public static class ClientMapper
{
    public static ClientDto VersDto(this Client c) => new(
        c.Id, c.Nom, c.Prenom, c.Telephone, c.AdressePostale, c.Email, c.DateCreation);

    public static Client VersEntite(this ClientSaisieDto saisie, DateTime dateCreation)
    {
        var client = new Client { DateCreation = dateCreation };
        saisie.AppliquerA(client);
        return client;
    }

    /// <summary>Copie la saisie (nettoyée) dans le client, sans toucher à l'Id ni à la date de création.</summary>
    public static void AppliquerA(this ClientSaisieDto saisie, Client client)
    {
        client.Nom = saisie.Nom.Trim();
        client.Prenom = saisie.Prenom.Trim();
        client.Telephone = saisie.Telephone.Trim();
        client.AdressePostale = saisie.AdressePostale.Trim();
        client.Email = NormaliserEmail(saisie.Email);
    }

    public static string NormaliserEmail(string email) => email.Trim().ToLowerInvariant();
}
