using Application.Departments.Commands;
using Application.Departments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DepartmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all active departments
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetDepartments()
        {
            var departments = await _mediator.Send(new GetDepartmentsQuery());
            return Ok(departments);
        }

        /// <summary>
        /// Get department by ID with its items
        /// </summary>
        /// <param name="id">Department ID</param>
        [HttpGet("{id}")]
        public async Task<ActionResult> GetDepartment(int id)
        {
            var department = await _mediator.Send(new GetDepartmentDetailQuery { Id = id });
            
            if (department == null)
                return NotFound();

            return Ok(department);
        }

        /// <summary>
        /// Create a new department (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateDepartment(CreateDepartmentCommand command)
        {
            var result = await _mediator.Send(command);
            
            if (result.Succeeded)
                return Ok(result.Data);

            return BadRequest(result.Errors);
        }

        /// <summary>
        /// Update a department (Admin only)
        /// </summary>
        /// <param name="id">Department ID</param>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateDepartment(int id, UpdateDepartmentCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            var result = await _mediator.Send(command);
            
            if (result.Succeeded)
                return NoContent();

            return BadRequest(result.Errors);
        }

        /// <summary>
        /// Delete a department (soft delete - Admin only)
        /// </summary>
        /// <param name="id">Department ID</param>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var result = await _mediator.Send(new DeleteDepartmentCommand { Id = id });
            
            if (result.Succeeded)
                return NoContent();

            return BadRequest(result.Errors);
        }
    }
}