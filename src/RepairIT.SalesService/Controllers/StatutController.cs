using Microsoft.AspNetCore.Mvc;

namespace RepairIT.SalesService.Controllers;

/// <summary>Point de contrôle du service ventes.</summary>
[ApiController]
[Route("api/statut")]
public class StatutController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public IActionResult Obtenir() => Ok(new
    {
        Service = "RepairIT.SalesService",
        Statut = "En ligne",
        Version = configuration["Service:Version"]
    });
}
