using Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Productos.Commands
{
    public record CrearProductoCommand : IRequest<Guid>
    {
        public string Nombre { get; init; } = null!;
        public string Descripcion { get; init; } = null!;
        public decimal Precio { get; init; }
        public int Stock { get; init; }
        public Guid? FamiliaId { get; init; }
    }

    public class CrearProductoCommandHandler : IRequestHandler<CrearProductoCommand, Guid>
    {
        private readonly IAppDbContext _context;
        public CrearProductoCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CrearProductoCommand request, CancellationToken cancellationToken)
        {
            var producto = new Producto(request.Nombre, request.Descripcion, request.Precio, request.Stock, request.FamiliaId);
            await _context.Productos.AddAsync(producto, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return producto.Id;
        }
    }
}
