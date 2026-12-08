namespace EntityLayer.Inventario
{
    // Representa una fila de la tabla Producto.
    public class Producto
    {
        private int idProducto;
        private string codigo;
        private string nombre;
        private string categoria;
        private int stock;
        private decimal precioUnitario;

        public int IdProducto { get { return idProducto; } set { idProducto = value; } }
        public string Codigo { get { return codigo; } set { codigo = value; } }
        public string Nombre { get { return nombre; } set { nombre = value; } }
        public string Categoria { get { return categoria; } set { categoria = value; } }
        public int Stock { get { return stock; } set { stock = value; } }
        public decimal PrecioUnitario { get { return precioUnitario; } set { precioUnitario = value; } }
    }
}
