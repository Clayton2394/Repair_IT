using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos.Ventes;
using RepairIT.Shared.Export;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/ventes")]
public class VentesController(IVenteService service) : ControllerBase
{
    /// <summary>Historique des ventes, filtrable par période, client, vendeur et ordinateur.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VenteDto>>> Lister([FromQuery] FiltreVentesDto filtre)
    {
        if (!filtre.PeriodeValide)
        {
            return PeriodeInvalide();
        }

        return Ok(await service.ListerAsync(filtre));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VenteDto>> Obtenir(int id)
    {
        var vente = await service.ObtenirAsync(id);
        return vente is null ? NotFound() : Ok(vente);
    }

    /// <summary>Enregistre une vente : date du jour et montant (quantité × prix unitaire) calculés par le service.</summary>
    [HttpPost]
    public async Task<ActionResult<VenteDto>> Enregistrer(VenteSaisieDto saisie)
    {
        try
        {
            var vente = await service.EnregistrerAsync(saisie);
            return CreatedAtAction(nameof(Obtenir), new { id = vente.Id }, vente);
        }
        catch (VenteRefuseeException exception)
        {
            return BadRequest(new ProblemDetails { Title = "Vente refusée", Detail = exception.Message });
        }
    }

    /// <summary>Export CSV de l'historique, avec les mêmes filtres que la liste.</summary>
    [HttpGet("export")]
    public async Task<IActionResult> Exporter([FromQuery] FiltreVentesDto filtre)
    {
        if (!filtre.PeriodeValide)
        {
            return PeriodeInvalide();
        }

        var csv = await service.ExporterCsvAsync(filtre);
        return File(CsvExporter.EncoderPourExcel(csv), "text/csv", "ventes.csv");
    }

    private BadRequestObjectResult PeriodeInvalide() =>
        BadRequest(new ProblemDetails
        {
            Title = "Période invalide",
            Detail = "La date de début doit être antérieure ou égale à la date de fin."
        });
}
