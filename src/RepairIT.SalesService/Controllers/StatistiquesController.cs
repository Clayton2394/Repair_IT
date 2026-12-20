using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos.Statistiques;
using RepairIT.Shared.Export;

namespace RepairIT.SalesService.Controllers;

/// <summary>Tableau de bord des ventes.</summary>
[ApiController]
[Route("api/statistiques")]
public class StatistiquesController(IStatistiquesService service) : ControllerBase
{
    private const int TailleTopParDefaut = 5;
    private const int TailleTopMaximale = 50;

    /// <summary>Indicateurs généraux : nombre de ventes, panier moyen, CA du mois, meilleur vendeur…</summary>
    [HttpGet]
    public async Task<ActionResult<StatistiquesVentesDto>> Obtenir() =>
        Ok(await service.ObtenirStatistiquesAsync());

    /// <summary>Chiffre d'affaires total et par mois, ex. <c>?debut=2026-07-01&amp;fin=2026-12-31</c>.</summary>
    [HttpGet("chiffre-affaires")]
    public async Task<ActionResult<ChiffreAffairesDto>> ChiffreAffaires([FromQuery] DateOnly? debut, [FromQuery] DateOnly? fin)
    {
        if (!PeriodeValide(debut, fin))
        {
            return PeriodeInvalide();
        }

        return Ok(await service.CalculerChiffreAffairesAsync(debut, fin));
    }

    [HttpGet("chiffre-affaires/export")]
    public async Task<IActionResult> ExporterChiffreAffaires([FromQuery] DateOnly? debut, [FromQuery] DateOnly? fin)
    {
        if (!PeriodeValide(debut, fin))
        {
            return PeriodeInvalide();
        }

        var csv = await service.ExporterChiffreAffairesCsvAsync(debut, fin);
        return File(CsvExporter.EncoderPourExcel(csv), "text/csv", "chiffre-affaires.csv");
    }

    /// <summary>Les produits les plus vendus, ex. <c>?nombre=5</c> (entre 1 et 50).</summary>
    [HttpGet("top-produits")]
    public async Task<ActionResult<IReadOnlyList<TopProduitDto>>> TopProduits(
        [FromQuery, Range(1, TailleTopMaximale)] int nombre = TailleTopParDefaut) =>
        Ok(await service.ObtenirTopProduitsAsync(nombre));

    [HttpGet("top-produits/export")]
    public async Task<IActionResult> ExporterTopProduits(
        [FromQuery, Range(1, TailleTopMaximale)] int nombre = TailleTopParDefaut)
    {
        var csv = await service.ExporterTopProduitsCsvAsync(nombre);
        return File(CsvExporter.EncoderPourExcel(csv), "text/csv", "top-produits.csv");
    }

    private static bool PeriodeValide(DateOnly? debut, DateOnly? fin) => debut is null || fin is null || debut <= fin;

    private BadRequestObjectResult PeriodeInvalide() =>
        BadRequest(new ProblemDetails { Title = "Période invalide", Detail = "La date de début doit précéder la date de fin." });
}
