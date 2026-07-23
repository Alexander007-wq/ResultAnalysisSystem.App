using ResultAnalysisSystem.Application.DTOs.Courses;

namespace ResultAnalysisSystem.Application.Contracts;

public interface ICourseService
{
    Task<IEnumerable<GetCourseDto>> GetCoursesAsync();

    Task<GetCourseDto?> GetCourseByIdAsync(int courseId);

    Task<GetCourseDto> CreateCourseAsync(CreateCourseDto createCourseDto);

    Task<GetCourseDto?> UpdateCourseAsync(int courseId, UpdateCourseDto updateCourseDto);

    Task<bool> DeleteCourseAsync(int courseId);
}