using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Monitoring.Functions;

public sealed class GetIncidents(IIncidentStore store)
{
    private const int DefaultLimit = 50;

    [Function("GetIncidents")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "incidents")] HttpRequest req, CancellationToken cancelToken)
    {
        var incidents = await store.GetRecentAsync(DefaultLimit, cancelToken);
        return new OkObjectResult(incidents);
    }
}