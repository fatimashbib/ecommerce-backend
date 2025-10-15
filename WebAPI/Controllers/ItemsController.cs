using Application.Items.Commands;
using Application.Items.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all active items
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetItems()
        {
            var items = await _mediator.Send(new GetItemsQuery());
            return Ok(items);
        }

        /// <summary>
        /// Get items by department
        /// </summary>
        /// <param name="departmentId">Department ID</param>
        [HttpGet("department/{departmentId}")]
        public async Task<ActionResult> GetItemsByDepartment(int departmentId)
        {
            var items = await _mediator.Send(new GetItemsByDepartmentQuery { DepartmentId = departmentId });
            return Ok(items);
        }

        /// <summary>
        /// Get item by ID
        /// </summary>
        /// <param name="id">Item ID</param>
        [HttpGet("{id}")]
        public async Task<ActionResult> GetItem(int id)
        {
            var item = await _mediator.Send(new GetItemDetailQuery { Id = id });

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        /// <summary>
        /// Create a new item (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateItem([FromForm] CreateItemRequest request)
        {
            byte[] imageData;
            if (request.ImageFile != null && request.ImageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await request.ImageFile.CopyToAsync(memoryStream);
                    imageData = memoryStream.ToArray();
                }
            }
            else
            {
                return BadRequest("Image file is required");
            }

            var command = new CreateItemCommand
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                ImageData = imageData,
                FileName = request.ImageFile.FileName,
                ContentType = request.ImageFile.ContentType,
                StockQuantity = request.StockQuantity,
                DepartmentId = request.DepartmentId
            };

            var result = await _mediator.Send(command);

            if (result.Succeeded)
                return Ok(result.Data);

            return BadRequest(result.Errors);
        }

        /// <summary>
        /// Update an item (Admin only)
        /// </summary>
        /// <param name="id">Item ID</param>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateItem(int id, [FromForm] UpdateItemRequest request)
        {
            byte[]? imageData = null;
            string? fileName = null;
            string? contentType = null;

            if (request.ImageFile != null && request.ImageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await request.ImageFile.CopyToAsync(memoryStream);
                    imageData = memoryStream.ToArray();
                }
                fileName = request.ImageFile.FileName;
                contentType = request.ImageFile.ContentType;
            }

            var command = new UpdateItemCommand
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                ImageData = imageData,
                FileName = fileName,
                ContentType = contentType,
                StockQuantity = request.StockQuantity,
                IsActive = request.IsActive,
                DepartmentId = request.DepartmentId
            };

            var result = await _mediator.Send(command);

            if (result.Succeeded)
                return NoContent();

            return BadRequest(result.Errors);
        }


        /// <summary>
        /// Delete an item (soft delete - Admin only)
        /// </summary>
        /// <param name="id">Item ID</param>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteItem(int id)
        {
            var result = await _mediator.Send(new DeleteItemCommand { Id = id });

            if (result.Succeeded)
                return NoContent();

            return BadRequest(result.Errors);
        }
    }

    public class CreateItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public IFormFile ImageFile { get; set; } = null!;
        public int StockQuantity { get; set; }
        public int DepartmentId { get; set; }
    }

    public class UpdateItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public IFormFile? ImageFile { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }
    }
}