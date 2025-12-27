using CareerX_dotnet.ApiRequest;
using CareerX_dotnet.Data;
using CareerX_dotnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CareerX_dotnet.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StudentProfileController : ControllerBase
{
    private readonly StudentProfileService _studentProfileService;
    private readonly ApplicationDbContext _context;

    public StudentProfileController(StudentProfileService studentProfileService, ApplicationDbContext context)
    {
        _studentProfileService = studentProfileService;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudentProfile([FromBody] StudentProfileRequest request)
    {
        try
        {
            var userId = GetUserIdFromToken();
            var response = await _studentProfileService.CreateStudentProfileAsync(userId, request);
            return CreatedAtAction(nameof(GetStudentProfile), new { userId = userId }, response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetStudentProfile()
    {
        try
        {
            var userId = GetUserIdFromToken();
            var response = await _studentProfileService.GetStudentProfileAsync(userId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut]
    public async Task<IActionResult> UpdateStudentProfile([FromBody] StudentProfileRequest request)
    {
        try
        {
            var userId = GetUserIdFromToken();
            var response = await _studentProfileService.UpdateStudentProfileAsync(userId, request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteStudentProfile()
    {
        try
        {
            var userId = GetUserIdFromToken();
            var result = await _studentProfileService.DeleteStudentProfileAsync(userId);
            
            if (result)
            {
                return Ok(new { message = "Student profile deleted successfully" });
            }
            
            return NotFound(new { message = "Student profile not found" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private int GetUserIdFromToken()
    {
        var userName = User.FindFirst(ClaimTypes.Name)?.Value;
        
        if (string.IsNullOrEmpty(userName))
        {
            throw new UnauthorizedAccessException("Username not found in token");
        }

        var user = _context.Users.FirstOrDefault(u => u.Name == userName);
        
        if (user == null)
        {
            throw new UnauthorizedAccessException("User not found");
        }

        return user.UserId;
    }
}

