using Microsoft.AspNetCore.Mvc;

namespace RepairIT.CustomerService.Controllers;

/// <summary>Point de contrôle du service (squelette, fonctionnalités clients prévues en V2).</summary>
[ApiController]
[Route("api/statut")]
public class StatutController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public IActionResult Obtenir() => Ok(new
    {
        Service = "RepairIT.CustomerService",
        Statut = "En ligne",
        Version = configuration["Service:Version"]
    });
}
