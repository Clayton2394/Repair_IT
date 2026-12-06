using Microsoft.AspNetCore.Mvc;

namespace RepairIT.RepairService.Controllers;

/// <summary>Point de contrôle permettant de vérifier que le service est démarré.</summary>
[ApiController]
[Route("api/statut")]
public class StatutController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public IActionResult Obtenir() => Ok(new
    {
        Service = "RepairIT.RepairService",
        Statut = "En ligne",
        Version = configuration["Service:Version"]
    });
}
