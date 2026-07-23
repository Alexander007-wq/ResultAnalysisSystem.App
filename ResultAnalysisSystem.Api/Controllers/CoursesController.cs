using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using ResultAnalysisSystem.Application.Contracts;
using ResultAnalysisSystem.Application.DTOs.Courses;

namespace ResultAnalysisSystem.Api.Controllers;

[Route("api/courses")]
[ApiController]
[Authorize]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCourseDto>>> GetCourses()
    {
        var courses = await courseService.GetCoursesAsync();

        return Ok(courses);
    }

    [HttpGet("{courseId:int}")]
    public async Task<ActionResult<GetCourseDto>> GetCourseById([FromRoute] int courseId)
    {
        var course = await courseService.GetCourseByIdAsync(courseId);

        if (course == null)
        {
            return NotFound(new
            {
                message = "Course not found."
            });
        }

        return Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<GetCourseDto>> CreateCourse([FromBody] CreateCourseDto createCourseDto)
    {
        var createdCourse = await courseService.CreateCourseAsync(createCourseDto);

        return CreatedAtAction(
            nameof(GetCourseById),
            new { courseId = createdCourse.CourseId },
            createdCourse);
    }

    [HttpPut("{courseId:int}")]
    public async Task<ActionResult<GetCourseDto>> UpdateCourse(
        [FromRoute] int courseId,
        [FromBody] UpdateCourseDto updateCourseDto)
    {
        var updatedCourse = await courseService.UpdateCourseAsync(courseId, updateCourseDto);

        if (updatedCourse == null)
        {
            return NotFound(new
            {
                message = "Course not found."
            });
        }

        return Ok(updatedCourse);
    }

    [HttpDelete("{courseId:int}")]
    public async Task<IActionResult> DeleteCourse([FromRoute] int courseId)
    {
        var deleted = await courseService.DeleteCourseAsync(courseId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Course not found."
            });
        }

        return NoContent();
    }
}