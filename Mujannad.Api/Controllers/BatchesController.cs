using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mujannad.Api.Common.ResultPattern;
using Mujannad.Api.DTOs.Batches;
using Mujannad.Api.Services;

namespace Mujannad.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BatchesController (IBatchService batchService) : ControllerBase
{
    private readonly IBatchService _batchService = batchService;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var batches = await _batchService.GetAllAsync(cancellationToken);
        return Ok(batches);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _batchService.GetByIdAsync(id, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost]
    public async Task<IActionResult> Create (CreateBatchRequest request, CancellationToken cancellationToken)
    {
        var result = await _batchService.CreateAsync(request, cancellationToken);

        return result.IsSuccess ? Created() : result.ToProblem();
    }


}
