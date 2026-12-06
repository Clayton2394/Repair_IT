using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos.Clients;
using RepairIT.Shared.Export;

namespace RepairIT.CustomerService.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(IClientService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> Lister() =>
        Ok(await service.ListerAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> Obtenir(int id)
    {
        var client = await service.ObtenirAsync(id);
        return client is null ? NotFound() : Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Creer(ClientSaisieDto saisie)
    {
        try
        {
            var client = await service.CreerAsync(saisie);
            return CreatedAtAction(nameof(Obtenir), new { id = client.Id }, client);
        }
        catch (EmailDejaUtiliseException exception)
        {
            return EmailEnConflit(exception);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientDto>> Modifier(int id, ClientSaisieDto saisie)
    {
        try
        {
            var client = await service.ModifierAsync(id, saisie);
            return client is null ? NotFound() : Ok(client);
        }
        catch (EmailDejaUtiliseException exception)
        {
            return EmailEnConflit(exception);
        }
    }

    [HttpGet("export")]
    public async Task<IActionResult> Exporter()
    {
        var csv = await service.ExporterCsvAsync();
        return File(CsvExporter.EncoderPourExcel(csv), "text/csv", "clients.csv");
    }

    private ConflictObjectResult EmailEnConflit(EmailDejaUtiliseException exception) =>
        Conflict(new ProblemDetails { Title = "Email déjà utilisé", Detail = exception.Message });
}
