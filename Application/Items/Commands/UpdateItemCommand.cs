using Application.Common.Interfaces;
using Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Items.Commands
{
    public record UpdateItemCommand : IRequest<Result>
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public string? FileName { get; init; }
        public string? ContentType { get; init; }
        public byte[]? ImageData { get; init; }
        public int StockQuantity { get; init; }
        public bool IsActive { get; init; }
        public int DepartmentId { get; init; }
    }

    public class UpdateItemCommandHandler : IRequestHandler<UpdateItemCommand, Result>
    {
        private readonly IApplicationDbContext _context;
        private readonly IImageService _imageService;

        public UpdateItemCommandHandler(IApplicationDbContext context, IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public async Task<Result> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

            if (item == null)
                return Result.Failure("Item not found");

            // Verify department exists
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId && d.IsActive, cancellationToken);

            if (department == null)
                return Result.Failure("Department not found");

            // Update image if new file data is provided
            if (request.ImageData != null && request.ImageData.Length > 0 && 
                !string.IsNullOrEmpty(request.FileName))
            {
                try
                {
                    // Delete old image
                    if (!string.IsNullOrEmpty(item.ImageUrl))
                        _imageService.DeleteImage(item.ImageUrl);

                    // Save new image
                    item.ImageUrl = await _imageService.SaveImageAsync(
                        request.ImageData, 
                        request.FileName, 
                        request.ContentType ?? "image/jpeg");
                }
                catch (ArgumentException ex)
                {
                    return Result.Failure(ex.Message);
                }
            }

            item.Name = request.Name;
            item.Description = request.Description;
            item.Price = request.Price;
            item.StockQuantity = request.StockQuantity;
            item.IsActive = request.IsActive;
            item.DepartmentId = request.DepartmentId;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}