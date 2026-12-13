using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using UMS.BLL.ApiResults;
using UMS.BLLMidterm.DTOs;
using UMS.BLLMidterm.Services;

namespace Midterm.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse>> GetAllRegistrations()
    {
        return Ok(await _registrationService.GetAllRegistrations());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationById(int id)
    {
        var result = await _registrationService.GetRegistrationById(id);
        return StatusCode((int)result.Status, result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse>> AddRegistration(RegistrationRequestDto request)
    {
        var result = await _registrationService.AddRegistration(request);
        if (result.Status == ApiResponseCode.Created && result.Data is RegistrationResponseDto registration)
        {
            return CreatedAtAction(nameof(GetRegistrationById), new { id = registration.Id }, result);
        }

        return StatusCode((int)result.Status, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse>> UpdateRegistration(int id, RegistrationRequestDto request)
    {
        var result = await _registrationService.UpdateRegistration(id, request);
        return StatusCode((int)result.Status, result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> DeleteRegistration(int id)
    {
        var result = await _registrationService.DeleteRegistration(id);
        if (result.Status == ApiResponseCode.NoContent)
        {
            return NoContent();
        }

        return StatusCode((int)result.Status, result);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsByStudent(int studentId)
    {
        return Send(await _registrationService.GetRegistrationsByStudent(studentId));
    }

    [HttpGet("course/{courseId:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsByCourse(int courseId)
    {
        return Send(await _registrationService.GetRegistrationsByCourse(courseId));
    }

    [HttpGet("semester/{semesterId:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsBySemester(int semesterId)
    {
        return Send(await _registrationService.GetRegistrationsBySemester(semesterId));
    }

    [HttpGet("student/{studentId:int}/course/{courseId:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsByStudentAndCourse(int studentId, int courseId)
    {
        return Send(await _registrationService.GetRegistrationsByStudentAndCourse(studentId, courseId));
    }

    [HttpGet("student/{studentId:int}/semester/{semesterId:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsByStudentAndSemester(int studentId, int semesterId)
    {
        return Send(await _registrationService.GetRegistrationsByStudentAndSemester(studentId, semesterId));
    }

    [HttpGet("course/{courseId:int}/semester/{semesterId:int}")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsByCourseAndSemester(int courseId, int semesterId)
    {
        return Send(await _registrationService.GetRegistrationsByCourseAndSemester(courseId, semesterId));
    }

    [HttpGet("count")]
    public async Task<ActionResult<ApiResponse>> CountRegistrations()
    {
        return Send(await _registrationService.CountRegistrations());
    }

    [HttpGet("count/student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse>> CountRegistrationsByStudent(int studentId)
    {
        return Send(await _registrationService.CountRegistrationsByStudent(studentId));
    }

    [HttpGet("count/course/{courseId:int}")]
    public async Task<ActionResult<ApiResponse>> CountRegistrationsByCourse(int courseId)
    {
        return Send(await _registrationService.CountRegistrationsByCourse(courseId));
    }

    [HttpGet("count/semester/{semesterId:int}")]
    public async Task<ActionResult<ApiResponse>> CountRegistrationsBySemester(int semesterId)
    {
        return Send(await _registrationService.CountRegistrationsBySemester(semesterId));
    }

    [HttpGet("exists")]
    public async Task<ActionResult<ApiResponse>> RegistrationExists(int studentId, int courseId, int semesterId)
    {
        return Send(await _registrationService.RegistrationExists(studentId, courseId, semesterId));
    }

    [HttpGet("latest")]
    public async Task<ActionResult<ApiResponse>> GetLatestRegistration()
    {
        return Send(await _registrationService.GetLatestRegistration());
    }

    [HttpGet("oldest")]
    public async Task<ActionResult<ApiResponse>> GetOldestRegistration()
    {
        return Send(await _registrationService.GetOldestRegistration());
    }

    [HttpGet("date-range")]
    public async Task<ActionResult<ApiResponse>> GetRegistrationsByDateRange(
        [BindRequired] DateTime from, [BindRequired] DateTime to)
    {
        return Send(await _registrationService.GetRegistrationsByDateRange(from, to));
    }

    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponse>> GetPaginatedRegistrations(int page = 1, int pageSize = 10)
    {
        return Send(await _registrationService.GetPaginatedRegistrations(page, pageSize));
    }

    private ActionResult<ApiResponse> Send(ApiResponse result)
    {
        return StatusCode((int)result.Status, result);
    }
}
