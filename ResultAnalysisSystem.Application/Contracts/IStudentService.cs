using ResultAnalysisSystem.Application.DTOs.Students;

namespace ResultAnalysisSystem.Application.Contracts;

public interface IStudentService
{
    Task<IEnumerable<GetStudentDto>> GetStudentsAsync();

    Task<GetStudentDto?> GetStudentByIdAsync(int studentId);

    Task<GetStudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);

    Task<GetStudentDto?> UpdateStudentAsync(int studentId, UpdateStudentDto updateStudentDto);

    Task<bool> DeleteStudentAsync(int studentId);
}