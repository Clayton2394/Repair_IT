namespace RepairIT.CustomerService.Services;

/// <summary>Levée quand on tente d'enregistrer un client avec un email déjà utilisé par un autre client.</summary>
public class EmailDejaUtiliseException(string email)
    : Exception($"L'email « {email} » est déjà utilisé par un autre client.");
