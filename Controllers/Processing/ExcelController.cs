using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Services.Processing;

namespace RctDataFeed10.Api.Controllers.Processing;

[ApiController]
[Route("api/[controller]")]
public class ExcelController : ControllerBase
{
    private readonly ICreateWorksheetService createWorksheetService;
    private readonly ILoggingBroker logger;
    private readonly IStorageBroker storageBroker;

    public ExcelController(
        ICreateWorksheetService createWorksheetService,
        ILoggingBroker logger,
        IStorageBroker storageBroker)
    {
        this.createWorksheetService = createWorksheetService;
        this.logger = logger;
        this.storageBroker = storageBroker;
    }

    [HttpGet("{viewName}")]
    [ResponseCache(Duration = 600)]
    public async Task<IActionResult> Generate(string viewName)
    {
        var contentType = "application/vnd.openXlsformats-officedocument.spreadsheetml.sheet";
        var fileName = $"{viewName}.xlsx";

        MemoryStream stream = await this.createWorksheetService.Create(viewName);

        if (stream == null)
        {
            return NotFound();
        }

        byte[] results = stream.ToArray();

        return File(results, contentType, fileName);
    }
}

