using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nananom_Farm.Models;
using Nananom_Farm.Services;
using System.Security.Claims;

namespace Nananom_Farm.Controllers
{
    public class ServicesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public ServicesController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // GET: ServicesController
        [HttpGet]
        [Route("api/v1/services")]
        [ServiceFilter(typeof(ApiKeyAuthFilter))]
        public async Task<ActionResult> GetServices()
        {
            try
            {
                var services = await _context.Services
                    .Select(s => new { s.Id, s.Servicename, s.Description, s.CreatedAt, s.UpdatedAt })
                    .ToArrayAsync();

                if (services == null)
                    return Ok("Service list is empty");

                return Ok(services);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // GET: ServicesController/Details/{id}
        [HttpGet]
        [Route("api/v1/services/{id}")]
        public async Task<ActionResult> GetService(string id)
        {
            try
            {
                // The rest of your validation logic
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest("User ID is required.");

                if (!Guid.TryParse(id, out _))
                    return BadRequest("Invalid User ID format.");

                var service = await _context.Services
                    .Where(u => u.Id == id).Select(u => new { u.Id, u.Servicename, u.Description })
                    .FirstOrDefaultAsync();

                if (service == null)
                    return NotFound("Service not found.");

                return Ok(service);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // GET: ServicesController/Create
        [HttpPost("admin-support-agent")]
        [Route("api/v1/services/create")]
        [Authorize(Roles = "Administrator, Support Agent")]
        public async Task<ActionResult> CreateService([FromBody] Service data)
        {
            try
            {
                // Check if the data is null
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (string.IsNullOrWhiteSpace(data.Servicename))
                    return BadRequest("Servicename is required.");
                if (string.IsNullOrWhiteSpace(data.Description))
                    return BadRequest("Description is required");

                bool serviceExists = await _context.Services
                                           .AnyAsync(s => s.Servicename.ToLower() == data.Servicename.ToLower()
                                                       && s.Description.ToLower() == data.Description.ToLower());

                if (serviceExists)
                {
                    return BadRequest("A service with this name and description already exists.");
                }

                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not found in token.");

                Service service = new Service
                {
                    Servicename = data.Servicename,
                    Description = data.Description,
                    UserId = userId
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                return Ok("New service added.");
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // POST: ServicesController/Create
        [HttpPut("admin-suport-agent")]
        [Route("api/v1/services/update/{id}")]
        [Authorize(Roles = "Administrator, Support Agent")]
        public async Task<ActionResult> UpdateService(string id, [FromBody] Service data)
        {
            try
            {
                // Check if the data is null
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (!Guid.TryParse(id, out _))
                    return BadRequest("Invalid User ID format.");

                var service = await _context.Services.FirstOrDefaultAsync(u => u.Id == id);
                if (service == null)
                    return BadRequest("Service not found.");

                bool updated = false;

                if (!string.IsNullOrWhiteSpace(data.Servicename) && service.Servicename != data.Servicename)
                {
                    service.Servicename = data.Servicename;
                    updated = true;
                }

                if (!string.IsNullOrWhiteSpace(data.Description) && service.Description != data.Description)
                {
                    service.Description = data.Description;
                    updated = true;
                }

                bool serviceExists = await _context.Services
                                           .AnyAsync(s => s.Servicename.ToLower() == data.Servicename.ToLower()
                                                       && s.Description.ToLower() == data.Description.ToLower());

                if (serviceExists)
                {
                    return BadRequest("A service with this name and description already exists.");
                }

                if (!updated)
                    return BadRequest("No changes detected.");

                service.UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                _context.Services.Add(service);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: ServicesController/Delete/{id}
        [HttpDelete("admin-agent-support")]
        [Route("api/v1/services/delete/{id}")]
        [Authorize(Roles = "Administrator, Support Agent")]
        public async Task<ActionResult> DeleteService(string id)
        {
            try
            {
                if (!Guid.TryParse(id, out _))
                    return BadRequest("Invalid User ID format.");

                var service = await _context.Services.FirstOrDefaultAsync(u => u.Id == id);
                if (service != null)
                    return NotFound("Service not found.");

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            { return BadRequest(ex.Message); }
        }
    }
}
