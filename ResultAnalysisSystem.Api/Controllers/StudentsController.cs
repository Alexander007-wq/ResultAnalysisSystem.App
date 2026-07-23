using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResultAnalysisSystem.Application.Contracts;
using ResultAnalysisSystem.Application.DTOs.Students;

namespace ResultAnalysisSystem.Api.Controllers;

[Route("api/students")]
[ApiController]
[Authorize]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetStudentDto>>> GetStudents()
    {
        var students = await studentService.GetStudentsAsync();

        return Ok(students);
    }

    [HttpGet("{studentId:int}")]
    public async Task<ActionResult<GetStudentDto>> GetStudentById([FromRoute] int studentId)
    {
        var student = await studentService.GetStudentByIdAsync(studentId);

        if (student == null)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<GetStudentDto>> CreateStudent([FromBody] CreateStudentDto createStudentDto)
    {
        var createdStudent = await studentService.CreateStudentAsync(createStudentDto);

        return CreatedAtAction(
            nameof(GetStudentById),
            new { studentId = createdStudent.StudentId },
            createdStudent);
    }

    [HttpPut("{studentId:int}")]
    public async Task<ActionResult<GetStudentDto>> UpdateStudent(
        [FromRoute] int studentId,
        [FromBody] UpdateStudentDto updateStudentDto)
    {
        var updatedStudent = await studentService.UpdateStudentAsync(studentId, updateStudentDto);

        if (updatedStudent == null)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        return Ok(updatedStudent);
    }

    [HttpDelete("{studentId:int}")]
    public async Task<IActionResult> DeleteStudent([FromRoute] int studentId)
    {
        var deleted = await studentService.DeleteStudentAsync(studentId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        return NoContent();
    }
}