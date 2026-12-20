namespace RepairIT.SalesService.Configuration;

/// <summary>Paramètres métier des ventes (section « Ventes » de appsettings.json).</summary>
public class VentesOptions
{
    public const string Section = "Ventes";

    /// <summary>Quantité maximale d'un même ordinateur dans une vente (au-delà : vente refusée).</summary>
    public int QuantiteMaximaleParVente { get; set; } = 10;
}
