using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResultAnalysisSystem.Application.Contracts;
using ResultAnalysisSystem.Application.DTOs.Results;
using ResultAnalysisSystem.Common.Models;

namespace ResultAnalysisSystem.Api.Controllers;

[Route("api/results")]
[ApiController]
[Authorize]
public class ResultsController(IResultService resultService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetResultRecordDto>>> GetResults()
    {
        var result = await resultService.GetResultsAsync();

        if (result.IsFailure)
        {
            return ToErrorResponse(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpGet("{resultRecordId:int}")]
    public async Task<ActionResult<GetResultRecordDto>> GetResultById(
        [FromRoute] int resultRecordId)
    {
        var result = await resultService.GetResultByIdAsync(resultRecordId);

        if (result.IsFailure)
        {
            return ToErrorResponse(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<GetResultRecordDto>> CreateResult(
        [FromBody] CreateResultRecordDto createResultRecordDto)
    {
        var result = await resultService.CreateResultAsync(createResultRecordDto);

        if (result.IsFailure)
        {
            return ToErrorResponse(result.FirstError);
        }

        return CreatedAtAction(
            nameof(GetResultById),
            new { resultRecordId = result.Value!.ResultRecordId },
            result.Value);
    }

    [HttpPut("{resultRecordId:int}")]
    public async Task<ActionResult<GetResultRecordDto>> UpdateResult(
        [FromRoute] int resultRecordId,
        [FromBody] UpdateResultRecordDto updateResultRecordDto)
    {
        var result = await resultService.UpdateResultAsync(
            resultRecordId,
            updateResultRecordDto);

        if (result.IsFailure)
        {
            return ToErrorResponse(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{resultRecordId:int}")]
    public async Task<IActionResult> DeleteResult(
        [FromRoute] int resultRecordId)
    {
        var result = await resultService.DeleteResultAsync(resultRecordId);

        if (result.IsFailure)
        {
            return ToErrorResponse(result.FirstError);
        }

        return NoContent();
    }

    private ActionResult ToErrorResponse(Error error)
    {
        return error.Code switch
        {
            ErrorCodes.NotFound => NotFound(new { message = error.Description }),
            ErrorCodes.Validation => BadRequest(new { message = error.Description }),
            ErrorCodes.Conflict => Conflict(new { message = error.Description }),
            ErrorCodes.Unauthorized => Unauthorized(new { message = error.Description }),
            ErrorCodes.Forbidden => Forbid(),
            _ => BadRequest(new { message = error.Description })
        };
    }
}