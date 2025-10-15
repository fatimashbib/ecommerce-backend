using Application.Common.Interfaces;
using Application.Departments.Dtos;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Departments.Queries
{
    public record GetDepartmentDetailQuery : IRequest<DepartmentDetailDto?>
    {
        public int Id { get; init; }
    }

    public class GetDepartmentDetailQueryHandler : IRequestHandler<GetDepartmentDetailQuery, DepartmentDetailDto?>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetDepartmentDetailQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DepartmentDetailDto?> Handle(GetDepartmentDetailQuery request, CancellationToken cancellationToken)
        {
            var department = await _context.Departments
                .Include(d => d.Items.Where(i => i.IsActive))
                .FirstOrDefaultAsync(d => d.Id == request.Id && d.IsActive, cancellationToken);

            return department == null ? null : _mapper.Map<DepartmentDetailDto>(department);
        }
    }
}