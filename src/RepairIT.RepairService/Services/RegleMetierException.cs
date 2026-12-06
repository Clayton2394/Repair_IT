namespace RepairIT.RepairService.Services;

/// <summary>Levée quand une action est refusée par une règle métier (traduite en 409 Conflict).</summary>
public class RegleMetierException(string message) : Exception(message);
