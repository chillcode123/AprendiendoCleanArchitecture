namespace Domain
{
    public class Familia : BaseEntity
    {
        // Propiedades
        #region Propiedades
        public string Nombre { get; set; } = string.Empty;
        #endregion
        // Navegacion - EF Core
        #region Navegacion - EF Corex
        public Guid? PadreId { get; set; }
        public Familia? Padre { get; set; }
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
        #endregion
        // Constructor
        #region Constructor
        private Familia() : base() { }
        public Familia(string nombre, Guid? padreId = null) : this()
        {
            Nombre = nombre;
            if (padreId != null)
            {
                PadreId = padreId.Value;
            }
        }
        #endregion
    }
}
