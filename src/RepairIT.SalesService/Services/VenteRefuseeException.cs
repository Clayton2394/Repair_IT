namespace RepairIT.SalesService.Services;

/// <summary>Levée quand une vente ne respecte pas une règle métier (traduite en 400 Bad Request).</summary>
public class VenteRefuseeException(string message) : Exception(message);
