using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Producto : BaseEntity
    {
        // Propiedades
        #region Propiedades
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        #endregion
        // Navegacion - EF Core
        #region Navegacion - EF Core
        public Guid FamiliaId { get; set; }
        public Familia Familia { get; set; } = null!;
        #endregion

        // Constructor
        #region Constructor
        private Producto() : base() { }
        public Producto(string nombre, string descripcion, decimal precio, int stock, Guid? familiaId = null) : this()
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
            if (familiaId != null)
            {
                FamiliaId = familiaId.Value;
            }
        }
        #endregion

    }
}
