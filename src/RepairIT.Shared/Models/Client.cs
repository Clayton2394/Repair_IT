namespace RepairIT.Shared.Models;

/// <summary>Client de la boutique (particulier ou professionnel) : dépose des réparations et achète des ordinateurs.</summary>
public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string AdressePostale { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
}
