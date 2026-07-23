using Microsoft.EntityFrameworkCore;
using ResultAnalysisSystem.Application.Contracts;
using ResultAnalysisSystem.Application.DTOs.Results;
using ResultAnalysisSystem.Application.Services;
using ResultAnalysisSystem.Common.Models;
using ResultAnalysisSystem.Domain.Entities;

namespace ResultAnalysisSystem.Data.Services;

public class ResultService(ApplicationDbContext context) : IResultService
{
    public async Task<Result<IEnumerable<GetResultRecordDto>>> GetResultsAsync()
    {
        var results = await context.ResultRecords
            .Include(x => x.Student)
            .Include(x => x.Course)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        var resultDtos = results
            .Select(MapToDto)
            .ToList();

        return Result<IEnumerable<GetResultRecordDto>>.Success(resultDtos);
    }

    public async Task<Result<GetResultRecordDto>> GetResultByIdAsync(int resultRecordId)
    {
        var resultRecord = await context.ResultRecords
            .Include(x => x.Student)
            .Include(x => x.Course)
            .FirstOrDefaultAsync(x => x.ResultRecordId == resultRecordId);

        if (resultRecord is null)
        {
            return Result<GetResultRecordDto>.NotFound(
                new Error(ErrorCodes.NotFound, "Result record was not found."));
        }

        return Result<GetResultRecordDto>.Success(MapToDto(resultRecord));
    }

    public async Task<Result<GetResultRecordDto>> CreateResultAsync(
        CreateResultRecordDto createResultRecordDto)
    {
        var student = await context.Students
            .FirstOrDefaultAsync(x => x.StudentId == createResultRecordDto.StudentId);

        if (student is null)
        {
            return Result<GetResultRecordDto>.NotFound(
                new Error(ErrorCodes.NotFound, "Student does not exist."));
        }

        var course = await context.Courses
            .FirstOrDefaultAsync(x => x.CourseId == createResultRecordDto.CourseId);

        if (course is null)
        {
            return Result<GetResultRecordDto>.NotFound(
                new Error(ErrorCodes.NotFound, "Course does not exist."));
        }

        if (!GradingService.IsValidScore(createResultRecordDto.Score))
        {
            return Result<GetResultRecordDto>.BadRequest(
                new Error(ErrorCodes.Validation, "Score must be between 0 and 100."));
        }

        var academicSession = createResultRecordDto.AcademicSession.Trim();
        var semester = createResultRecordDto.Semester.Trim();

        var resultAlreadyExists = await context.ResultRecords
            .AnyAsync(x =>
                x.StudentId == createResultRecordDto.StudentId &&
                x.CourseId == createResultRecordDto.CourseId &&
                x.AcademicSession == academicSession &&
                x.Semester == semester);

        if (resultAlreadyExists)
        {
            return Result<GetResultRecordDto>.Conflict(
                new Error(
                    ErrorCodes.Conflict,
                    "A result already exists for this student, course, academic session, and semester."));
        }

        var resultRecord = new ResultRecord
        {
            StudentId = createResultRecordDto.StudentId,
            CourseId = createResultRecordDto.CourseId,
            Score = createResultRecordDto.Score,
            Grade = GradingService.GetGrade(createResultRecordDto.Score),
            GradePoint = GradingService.GetGradePoint(createResultRecordDto.Score),
            IsPass = GradingService.IsPassed(createResultRecordDto.Score, course.PassMark),
            Remark = GradingService.GetRemark(createResultRecordDto.Score, course.PassMark),
            AcademicSession = academicSession,
            Semester = semester,
            CreatedAt = DateTime.UtcNow
        };

        context.ResultRecords.Add(resultRecord);

        await context.SaveChangesAsync();

        resultRecord.Student = student;
        resultRecord.Course = course;

        return Result<GetResultRecordDto>.Success(MapToDto(resultRecord));
    }

    public async Task<Result<GetResultRecordDto>> UpdateResultAsync(
        int resultRecordId,
        UpdateResultRecordDto updateResultRecordDto)
    {
        var resultRecord = await context.ResultRecords
            .Include(x => x.Student)
            .Include(x => x.Course)
            .FirstOrDefaultAsync(x => x.ResultRecordId == resultRecordId);

        if (resultRecord is null)
        {
            return Result<GetResultRecordDto>.NotFound(
                new Error(ErrorCodes.NotFound, "Result record was not found."));
        }

        if (!GradingService.IsValidScore(updateResultRecordDto.Score))
        {
            return Result<GetResultRecordDto>.BadRequest(
                new Error(ErrorCodes.Validation, "Score must be between 0 and 100."));
        }

        var academicSession = updateResultRecordDto.AcademicSession.Trim();
        var semester = updateResultRecordDto.Semester.Trim();

        var duplicateResultExists = await context.ResultRecords
            .AnyAsync(x =>
                x.ResultRecordId != resultRecordId &&
                x.StudentId == resultRecord.StudentId &&
                x.CourseId == resultRecord.CourseId &&
                x.AcademicSession == academicSession &&
                x.Semester == semester);

        if (duplicateResultExists)
        {
            return Result<GetResultRecordDto>.Conflict(
                new Error(
                    ErrorCodes.Conflict,
                    "Another result already exists for this student, course, academic session, and semester."));
        }

        resultRecord.Score = updateResultRecordDto.Score;
        resultRecord.Grade = GradingService.GetGrade(updateResultRecordDto.Score);
        resultRecord.GradePoint = GradingService.GetGradePoint(updateResultRecordDto.Score);
        resultRecord.IsPass = GradingService.IsPassed(
            updateResultRecordDto.Score,
            resultRecord.Course.PassMark);
        resultRecord.Remark = GradingService.GetRemark(
            updateResultRecordDto.Score,
            resultRecord.Course.PassMark);
        resultRecord.AcademicSession = academicSession;
        resultRecord.Semester = semester;

        await context.SaveChangesAsync();

        return Result<GetResultRecordDto>.Success(MapToDto(resultRecord));
    }

    public async Task<Result> DeleteResultAsync(int resultRecordId)
    {
        var resultRecord = await context.ResultRecords
            .FirstOrDefaultAsync(x => x.ResultRecordId == resultRecordId);

        if (resultRecord is null)
        {
            return Result.NotFound(
                new Error(ErrorCodes.NotFound, "Result record was not found."));
        }

        context.ResultRecords.Remove(resultRecord);

        await context.SaveChangesAsync();

        return Result.Success();
    }

    private static GetResultRecordDto MapToDto(ResultRecord resultRecord)
    {
        return new GetResultRecordDto
        {
            ResultRecordId = resultRecord.ResultRecordId,

            StudentId = resultRecord.StudentId,
            MatricNumber = resultRecord.Student.MatricNumber,
            StudentName = $"{resultRecord.Student.FirstName} {resultRecord.Student.LastName}",

            CourseId = resultRecord.CourseId,
            CourseCode = resultRecord.Course.CourseCode,
            CourseTitle = resultRecord.Course.CourseTitle,

            Score = resultRecord.Score,
            Grade = resultRecord.Grade,
            GradePoint = resultRecord.GradePoint,
            IsPass = resultRecord.IsPass,
            Remark = resultRecord.Remark,

            AcademicSession = resultRecord.AcademicSession,
            Semester = resultRecord.Semester,
            CreatedAt = resultRecord.CreatedAt
        };
    }
}