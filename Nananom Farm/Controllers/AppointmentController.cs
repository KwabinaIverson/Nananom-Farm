using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nananom_Farm.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Nananom_Farm.Controllers
{
    // Sets the base route for the entire controller
    [Route("api/v1/appointments")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
        }

        // Only a user can create an appointment
        [HttpPost]
        [Route("create")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult> Create([FromBody] Appointment data)
        {
            try
            {
                // Validate incoming data
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Check for required fields
                if (string.IsNullOrWhiteSpace(data.AppointmentTitle) || string.IsNullOrWhiteSpace(data.AppointmentDescription))
                    return BadRequest("Title and Description are required.");

                // Get the userId from the authenticated user's token
                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not found in token.");

                // Create and populate the new appointment object
                Appointment appointment = new Appointment
                {
                    AppointmentDate = data.AppointmentDate,
                    AppointmentTitle = data.AppointmentTitle,
                    AppointmentStatus = "Pending",
                    AppointmentDescription = data.AppointmentDescription,
                    UserId = userId
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                return Ok("Appointment created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Only Admin and Support Agents can view all appointments
        [HttpGet]
        [Authorize(Roles = "Administrator, Support Agent")]
        public async Task<ActionResult<IEnumerable<Appointment>>> GetAll()
        {
            try
            {
                // Retrieve all appointments from the database
                var appointments = await _context.Appointments.ToListAsync();
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Only Admin and Support Agents can view individual appointments
        [HttpGet]
        [Route("{id}")]
        [Authorize(Roles = "Administrator, Support Agent")]
        public async Task<ActionResult<Appointment>> GetById(string id)
        {
            try
            {
                // Find the specific appointment by its ID
                var appointment = await _context.Appointments.FindAsync(id);

                if (appointment == null)
                    return NotFound("Appointment not found.");

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Only a user can view their own appointments
        [HttpGet]
        [Route("my-appointments")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<IEnumerable<Appointment>>> GetUserAppointments()
        {
            try
            {
                // Get the userId from the authenticated user's token
                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not found in token.");

                // Filter appointments by the current user's ID
                var userAppointments = await _context.Appointments
                                                       .Where(a => a.UserId == userId)
                                                       .ToListAsync();

                return Ok(userAppointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // A user can view and update an appointment belonging to them
        [HttpPut]
        [Route("{id}")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult> Update(string id, [FromBody] Appointment updatedAppointment)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(id);

                if (appointment == null)
                    return NotFound("Appointment not found.");

                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not found in token.");

                if (appointment.UserId != userId)
                {
                    return Forbid("You are not authorized to update this appointment.");
                }

                // Update the appointment properties from the request body
                appointment.AppointmentDate = updatedAppointment.AppointmentDate;
                appointment.AppointmentTitle = updatedAppointment.AppointmentTitle;
                appointment.AppointmentDescription = updatedAppointment.AppointmentDescription;

                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();

                return Ok("Appointment updated successfully.");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Appointments.AnyAsync(a => a.Id == id))
                {
                    return NotFound("Appointment not found after update attempt.");
                }
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(id);

                if (appointment == null)
                    return NotFound("Appointment not found.");

                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not found in token.");

                if (appointment.UserId != userId)
                {
                    return Forbid("You are not authorized to delete this appointment.");
                }

                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}