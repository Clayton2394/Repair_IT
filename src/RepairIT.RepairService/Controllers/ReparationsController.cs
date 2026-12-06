using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos.Reparations;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Export;

namespace RepairIT.RepairService.Controllers;

[ApiController]
[Route("api/reparations")]
public class ReparationsController(IReparationService service) : ControllerBase
{
    /// <summary>Liste les réparations, filtrables par statut ; les archivées sont exclues par défaut.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReparationDto>>> Lister(
        [FromQuery] StatutReparation? statut, [FromQuery] bool archivees = false) =>
        Ok(await service.ListerAsync(statut, archivees));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReparationDto>> Obtenir(int id)
    {
        var reparation = await service.ObtenirAsync(id);
        return reparation is null ? NotFound() : Ok(reparation);
    }

    /// <summary>Enregistre une réparation déposée (statut initial : En attente).</summary>
    [HttpPost]
    public async Task<ActionResult<ReparationDto>> Enregistrer(ReparationSaisieDto saisie)
    {
        var reparation = await service.EnregistrerAsync(saisie);
        return CreatedAtAction(nameof(Obtenir), new { id = reparation.Id }, reparation);
    }

    [HttpPut("{id:int}/statut")]
    public Task<ActionResult<ReparationDto>> ChangerStatut(int id, ChangementStatutDto changement) =>
        Appliquer(() => service.ChangerStatutAsync(id, changement.Statut));

    /// <summary>Clôture la réparation : statut Terminé, date de clôture et montant définitif.</summary>
    [HttpPut("{id:int}/cloturer")]
    public Task<ActionResult<ReparationDto>> Cloturer(int id, ClotureReparationDto cloture) =>
        Appliquer(() => service.CloturerAsync(id, cloture.MontantFinal));

    [HttpPut("{id:int}/archiver")]
    public Task<ActionResult<ReparationDto>> Archiver(int id) =>
        Appliquer(() => service.ArchiverAsync(id));

    [HttpGet("export")]
    public async Task<IActionResult> Exporter()
    {
        var csv = await service.ExporterCsvAsync();
        return File(CsvExporter.EncoderPourExcel(csv), "text/csv", "reparations.csv");
    }

    /// <summary>Traduit le résultat d'une modification : 200, 404 (introuvable) ou 409 (règle métier).</summary>
    private async Task<ActionResult<ReparationDto>> Appliquer(Func<Task<ReparationDto?>> modification)
    {
        try
        {
            var reparation = await modification();
            return reparation is null ? NotFound() : Ok(reparation);
        }
        catch (RegleMetierException exception)
        {
            return Conflict(new ProblemDetails { Title = "Action impossible", Detail = exception.Message });
        }
    }
}
