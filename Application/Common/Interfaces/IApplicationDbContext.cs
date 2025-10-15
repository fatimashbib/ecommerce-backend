using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Department> Departments { get; }
        DbSet<Item> Items { get; }
        
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}