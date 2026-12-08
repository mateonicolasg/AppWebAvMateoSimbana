using System;
using System.Collections.Generic;
using EntidadProducto = EntityLayer.Inventario.Producto;

namespace BLL.Inventario
{
    public class Producto
    {
        private readonly DAL.Inventario.Producto datos = new DAL.Inventario.Producto();

        public List<EntidadProducto> Listar() { return datos.Listar(); }

        public EntidadProducto Obtener(int id)
        {
            ValidarId(id);
            EntidadProducto item = datos.Obtener(id);
            if (item == null) throw new ArgumentException("El producto ya no existe. Actualiza el listado.");
            return item;
        }

        public void Crear(EntidadProducto item)
        {
            Validar(item);
            datos.Crear(item);
        }

        public void Actualizar(EntidadProducto item)
        {
            Validar(item);
            ValidarId(item.IdProducto);
            if (!datos.Actualizar(item)) throw new ArgumentException("El producto ya no existe. Actualiza el listado.");
        }

        public void Eliminar(int id)
        {
            ValidarId(id);
            if (!datos.Eliminar(id)) throw new ArgumentException("El producto ya no existe. Actualiza el listado.");
        }

        private void ValidarId(int id)
        {
            if (id <= 0) throw new ArgumentException("Selecciona un producto válido.");
        }

        // La validación se realiza en el servidor antes de acceder a la BD.
        private void Validar(EntidadProducto item)
        {
            if (item == null) throw new ArgumentException("Ingresa los datos del producto.");
            item.Codigo = (item.Codigo ?? "").Trim();
            item.Nombre = (item.Nombre ?? "").Trim();
            item.Categoria = (item.Categoria ?? "").Trim();
            if (item.Codigo.Length == 0 || item.Codigo.Length > 20)
                throw new ArgumentException("El código es obligatorio y permite hasta 20 caracteres.");
            if (item.Nombre.Length == 0 || item.Nombre.Length > 100)
                throw new ArgumentException("El producto es obligatorio y permite hasta 100 caracteres.");
            if (item.Categoria.Length == 0 || item.Categoria.Length > 50)
                throw new ArgumentException("La categoría es obligatoria y permite hasta 50 caracteres.");
            if (item.Stock < 0) throw new ArgumentException("El stock debe ser un entero mayor o igual a cero.");
            if (item.PrecioUnitario < 0 || item.PrecioUnitario > 99999999.99m || decimal.Round(item.PrecioUnitario, 2) != item.PrecioUnitario)
                throw new ArgumentException("El precio debe estar entre 0 y 99999999.99 y tener hasta dos decimales.");
        }
    }
}
