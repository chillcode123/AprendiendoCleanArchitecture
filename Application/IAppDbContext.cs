using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public interface IAppDbContext
    {
        DbSet<Producto> Productos { get; }
        DbSet<Familia> Familias { get; }


        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
