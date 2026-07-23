using ResultAnalysisSystem.Application.DTOs.Results;
using ResultAnalysisSystem.Common.Models;

namespace ResultAnalysisSystem.Application.Contracts;

public interface IResultService
{
    Task<Result<IEnumerable<GetResultRecordDto>>> GetResultsAsync();

    Task<Result<GetResultRecordDto>> GetResultByIdAsync(int resultRecordId);

    Task<Result<GetResultRecordDto>> CreateResultAsync(CreateResultRecordDto createResultRecordDto);

    Task<Result<GetResultRecordDto>> UpdateResultAsync(
        int resultRecordId,
        UpdateResultRecordDto updateResultRecordDto);

    Task<Result> DeleteResultAsync(int resultRecordId);
}