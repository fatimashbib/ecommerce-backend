using Application.Common.Interfaces;
using Application.Common.Models;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Items.Commands
{
    public record CreateItemCommand : IRequest<Result<int>>
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public byte[] ImageData { get; init; } = Array.Empty<byte>();
        public int StockQuantity { get; init; }
        public int DepartmentId { get; init; }
    }

    public class CreateItemCommandHandler : IRequestHandler<CreateItemCommand, Result<int>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IImageService _imageService;

        public CreateItemCommandHandler(IApplicationDbContext context, IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public async Task<Result<int>> Handle(CreateItemCommand request, CancellationToken cancellationToken)
        {
            // Verify department exists
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId && d.IsActive, cancellationToken);

            if (department == null)
            {
                return Result<int>.Failure("Department not found");
            }

            string imageUrl;
            try
            {
                // Save the image file
                imageUrl = await _imageService.SaveImageAsync(
                    request.ImageData, 
                    request.FileName, 
                    request.ContentType);
            }
            catch (ArgumentException ex)
            {
                return Result<int>.Failure(ex.Message);
            }

            var item = new Item
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                ImageUrl = imageUrl,
                StockQuantity = request.StockQuantity,
                DepartmentId = request.DepartmentId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<int>.Success(item.Id);
        }
    }
}