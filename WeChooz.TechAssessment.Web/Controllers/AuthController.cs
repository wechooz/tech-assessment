using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeChooz.TechAssessment.Application.DTOs.Authentication;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<AuthenticationResultDto>> Login([FromBody] LoginDto loginDto)
    {
        if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
        {
            return BadRequest(new AuthenticationResultDto
            {
                Success = false,
                Message = "Email and password are required"
            });
        }

        var user = await userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return BadRequest(new AuthenticationResultDto
            {
                Success = false,
                Message = "Invalid email or password"
            });
        }

        var result = await signInManager.PasswordSignInAsync(user, loginDto.Password, isPersistent: false, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            return BadRequest(new AuthenticationResultDto
            {
                Success = false,
                Message = "Invalid email or password"
            });
        }

        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "";

        var userDto = new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? "",
            FirstName = "",
            LastName = "",
            Role = role
        };

        return Ok(new AuthenticationResultDto
        {
            Success = true,
            Message = "Login successful",
            User = userDto
        });
    }


    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<AuthenticationResultDto>> Logout()
    {
        await signInManager.SignOutAsync();

        var result = new AuthenticationResultDto
        {
            Success = true,
            Message = "Logout successful"
        };

        return Ok(result);
    }

}