namespace RepairIT.Shared.Dtos.Ventes;

/// <summary>
/// Critères facultatifs de l'historique des ventes (paramètres de l'URL).
/// Les bornes de dates sont incluses : <c>?debut=2026-12-01&amp;fin=2026-12-31</c>.
/// </summary>
public class FiltreVentesDto
{
    public DateOnly? Debut { get; set; }
    public DateOnly? Fin { get; set; }
    public int? ClientId { get; set; }
    public int? UtilisateurId { get; set; }
    public int? OrdinateurId { get; set; }

    public bool PeriodeValide => Debut is null || Fin is null || Debut <= Fin;
}
