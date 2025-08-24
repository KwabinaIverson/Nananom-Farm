using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nananom_Farm.Models;
using Nananom_Farm.Services;
using System.ComponentModel.DataAnnotations;

namespace Nananom_Farm.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public UsersController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // GET: UsersController
        [HttpGet("admin-support-agents")]
        [Authorize(Roles = "Administrator, Support Agent")]
        [Route("api/v1/admin/users")]
        public async Task<ActionResult<List<Users>>> GetUsers()
        {
            try
            {
                var users = await _context.Users
                .Select(u => new { u.Id, u.FullName, u.Username, u.Email, u.CreatedAt, u.UpdatedAt })
                .ToListAsync();

                if (users == null || !users.Any())
                    return Ok("Users List is empty.");

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: UsersController/Details/{id}
        [HttpGet("admin and support agents")]
        [Authorize(Roles = "Administrator, Support Agent, User")]
        [Route("api/v1/users/{id}")]
        public async Task<ActionResult<Users>> Details(string id)
        {
            try
            {
                // Get the authenticated user's ID and role
                var currentUser = HttpContext.User;
                var currentUserId = currentUser.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (currentUser.IsInRole("Administrator") || currentUser.IsInRole("Support Agent") || currentUserId == id)
                {
                    // The rest of your validation logic
                    if (string.IsNullOrWhiteSpace(id))
                        return BadRequest("User ID is required.");

                    if (!Guid.TryParse(id, out _))
                        return BadRequest("Invalid User ID format.");

                    var user = await _context.Users
                        .Where(u => u.Id == id)
                        .Select(selector: u => new { u.Id, u.FullName, u.Username, u.Email, u.CreatedAt, u.UpdatedAt })
                        .FirstOrDefaultAsync();

                    if (user == null)
                        return NotFound("User not found.");

                    return Ok(user);
                }
                else
                {
                    return Forbid("You do not have permission to view this resource.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: UsersController/Create
        [HttpPost]
        [Route("api/v1/users/create")]
        [ServiceFilter(typeof(ApiKeyAuthFilter))]
        public async Task<ActionResult> Create([FromBody] Users data)
        {
            try
            {
                // Check if the data is null
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Check if all fields are empty
                if (string.IsNullOrWhiteSpace(data.FullName))
                    return BadRequest("FullName is required.");
                if (string.IsNullOrWhiteSpace(data.Username))
                    return BadRequest("Username is required.");
                if (string.IsNullOrWhiteSpace(data.Email))
                    return BadRequest("Email is required.");
                if (string.IsNullOrWhiteSpace(data.Password))
                    return BadRequest("Password is required.");
                
                // Check if the Email already exists
                bool emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == data.Email.ToLower());
                if (emailExists)
                    return BadRequest("Email already exists.");

                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
                if (role == null)
                    return BadRequest("Default role not found.");

                // Create a new user object
                Users users = new Users
                {
                    FullName = data.FullName,
                    Email = data.Email.ToLower(),
                    Password = Users.HashPassword(data.Password),
                    Username = data.Username,
                    RoleId = role.Id
                };

                _context.Users.Add(users);
                await _context.SaveChangesAsync();

                return Ok("User created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POSTt: UsersController/Login
        [HttpPost("user-only")]
        [Route("api/v1/users/login")]
        [AllowAnonymous]
        public async Task<ActionResult> Login([FromBody] LoginUserDto data)
        {
            try
            {
                // Check if the data is null
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Authenticate the user using the JwtService
                var user = await _jwtService.Authenticate(data.Email, data.Password);

                // If authentication fails, return a 401 Unauthorized response
                if (user == null)
                    return Unauthorized("Invalid email or password.");

                var token = _jwtService.GenerateToken(user);

                var result = new
                {
                    Token = token
                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: UsersController/Edit/{id}
        [HttpPut("user-only")]
        [Authorize(Roles = "User")]
        [Route("api/v1/users/edit/{id}")]
        public async Task<ActionResult> Edit(string id, [FromBody] Users data)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // check if id is a valid GUID
                if (!Guid.TryParse(id, out _))
                    return BadRequest("Invalid User ID format.");

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                    return NotFound("User not found.");

                bool updated = false;

                if (!string.IsNullOrWhiteSpace(data.FullName) && user.FullName != data.FullName)
                {
                    user.FullName = data.FullName;
                    updated = true;
                }

                if (!string.IsNullOrWhiteSpace(data.Username) && user.Username != data.Username)
                {
                    user.Username = data.Username;
                    updated = true;
                }

                if (!string.IsNullOrWhiteSpace(data.Email) && user.Email != data.Email)
                {
                    // Validate the email format
                    var emailAttribute = new EmailAddressAttribute();
                    if (!emailAttribute.IsValid(data.Email))
                    {
                        return BadRequest("Email is not valid.");
                    }
                    // Check if the Email already exists
                    bool emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == data.Email.ToLower() && u.Id != id);
                    if (emailExists)
                        return BadRequest("Email already exists.");
                    user.Email = data.Email.ToLower();
                    updated = true;
                }

                if (!string.IsNullOrWhiteSpace(data.Password))
                { 
                    user.Password = Users.HashPassword(data.Password);
                    updated = true;
                }

                if (!updated)
                    return BadRequest("No changes detected.");

                user.UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: UsersController/Delete/{id}
        [HttpDelete("user-only")]
        [Authorize(Roles = "User")]
        [Route("api/v1/users/delete/{id}")]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                if (id == null)
                    if (string.IsNullOrWhiteSpace(id))
                        return BadRequest("User ID is required.");

                // check if id is a valid GUID
                if (!Guid.TryParse(id, out _))
                    return BadRequest("Invalid User ID format.");

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                    return NotFound("User not found.");

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost("admin only")]
        [Authorize(Roles = "Administrator")]
        [Route("api/v1/admin/create/{id}")]
        public async Task<IActionResult> CreateSupportAgent([FromBody] Users data)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var supportRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Support Agent");
                if (supportRole == null)
                    return BadRequest("Support role not found.");

                bool emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == data.Email.ToLower());
                if (emailExists)
                    return BadRequest("Email already exists.");

                var user = new Users
                {
                    FullName = data.FullName,
                    Email = data.Email.ToLower(),
                    Username = data.Username,
                    Password = Users.HashPassword(data.Password),
                    RoleId = supportRole.Id
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok("Support agent added successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("api/v1/admin/login")]
        [ServiceFilter(typeof(ApiKeyAuthFilter))]
        public async Task<IActionResult> LoginAdmin([FromBody] LoginUserDto data)
        { 
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Authenticate the user using the JwtService
                var user = await _jwtService.Authenticate(data.Email, data.Password);

                // If authentication fails, return a 401 Unauthorized response
                if (user == null)
                    return Unauthorized("Invalid email or password.");

                if (user.Role.Name != "Administrator" && user.Role.Name != "Support Agent")
                {
                    return Unauthorized("Only admins and support agents can access this route.");
                }

                var token = _jwtService.GenerateToken(user);

                var result = new
                {
                    Token = token
                };
                return Ok(result);
            }
            catch (Exception ex)
            { return BadRequest(ex.Message); }
        }

    }
}
