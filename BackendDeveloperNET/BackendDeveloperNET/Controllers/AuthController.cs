using BackendDeveloperNET.Data;
using BackendDeveloperNET.DTOs;
using BackendDeveloperNET.Models;
using BackendDeveloperNET.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace BackendDeveloperNET.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _users;
    private readonly ITokenService _tokens;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly EmployeeDbContext _context;

    public AuthController(
        IUserService users,
        ITokenService tokens,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager, EmployeeDbContext context)
    {
        _users = users;
        _tokens = tokens;
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Username);
        if (user != null && await _userManager.CheckPasswordAsync(user, request.Password))
        {
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "";
            var token = _tokens.CreateToken(user.UserName, role);
            return Ok(new AuthResponse(token));
        }
        return Unauthorized();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Role = model.Role
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        // Crear el rol si no existe
        if (!await _roleManager.RoleExistsAsync(model.Role))
        {
            await _roleManager.CreateAsync(new IdentityRole(model.Role));
        }

        // Asignar rol al usuario
        await _userManager.AddToRoleAsync(user, model.Role);

        return Ok(new { Message = "Usuario registrado correctamente." });
    }
   
}