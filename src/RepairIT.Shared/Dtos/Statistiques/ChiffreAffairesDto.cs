namespace RepairIT.Shared.Dtos.Statistiques;

/// <summary>Chiffre d'affaires sur une période (bornes facultatives et incluses), détaillé par mois.</summary>
public record ChiffreAffairesDto(
    DateOnly? Debut,
    DateOnly? Fin,
    decimal Total,
    int NombreVentes,
    IReadOnlyList<ChiffreAffairesMensuelDto> ParMois);

/// <summary>Chiffre d'affaires d'un mois donné.</summary>
public record ChiffreAffairesMensuelDto(int Annee, int Mois, decimal Montant, int NombreVentes);
