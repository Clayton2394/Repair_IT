using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using RepairIT.RepairService.Controllers;

namespace RepairIT.RepairService.Tests.Controllers;

public class StatutControllerTests
{
    [Fact]
    public void Obtenir_RenvoieLeNomEtLaVersionDuService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Service:Version"] = "V2" })
            .Build();

        var resultat = new StatutController(configuration).Obtenir();

        var json = JsonSerializer.Serialize(Assert.IsType<OkObjectResult>(resultat).Value);
        Assert.Contains("\"Service\":\"RepairIT.RepairService\"", json);
        Assert.Contains("\"Version\":\"V2\"", json);
    }
}
