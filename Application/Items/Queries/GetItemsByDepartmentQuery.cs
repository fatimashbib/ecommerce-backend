using Application.Common.Interfaces;
using Application.Items.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Items.Queries
{
    public record GetItemsByDepartmentQuery : IRequest<List<ItemDto>>
    {
        public int DepartmentId { get; init; }
    }

    public class GetItemsByDepartmentQueryHandler : IRequestHandler<GetItemsByDepartmentQuery, List<ItemDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetItemsByDepartmentQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ItemDto>> Handle(GetItemsByDepartmentQuery request, CancellationToken cancellationToken)
        {
            return await _context.Items
                .Where(i => i.DepartmentId == request.DepartmentId && i.IsActive)
                .Include(i => i.Department)
                .ProjectTo<ItemDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}