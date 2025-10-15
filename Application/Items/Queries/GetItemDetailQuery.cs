using Application.Common.Interfaces;
using Application.Items.Dtos;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Items.Queries
{
    public record GetItemDetailQuery : IRequest<ItemDetailDto?>
    {
        public int Id { get; init; }
    }

    public class GetItemDetailQueryHandler : IRequestHandler<GetItemDetailQuery, ItemDetailDto?>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetItemDetailQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ItemDetailDto?> Handle(GetItemDetailQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.Items
                .Include(i => i.Department)
                .FirstOrDefaultAsync(i => i.Id == request.Id && i.IsActive, cancellationToken);

            return item == null ? null : _mapper.Map<ItemDetailDto>(item);
        }
    }
}