using Application.Productos.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ISender _sender;
        public ProductosController(ISender sender)
        {
            _sender = sender;
        }



        //  Crear un nuevo producto
        [HttpPost]
        public Task<Guid> CrearProducto([FromBody] CrearProductoCommand command, CancellationToken cancellationToken)
        {
            // Lógica para crear un producto
            return _sender.Send(command);
        }
    }
}
