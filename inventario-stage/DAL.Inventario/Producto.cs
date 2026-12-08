using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EntidadProducto = EntityLayer.Inventario.Producto;

namespace DAL.Inventario
{
    public class Producto
    {
        private SqlConnection CrearConexion()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["Inventario"].ConnectionString);
        }

        private EntidadProducto Leer(SqlDataReader reader)
        {
            EntidadProducto item = new EntidadProducto();
            item.IdProducto = reader.GetInt32(0);
            item.Codigo = reader.GetString(1);
            item.Nombre = reader.GetString(2);
            item.Categoria = reader.GetString(3);
            item.Stock = reader.GetInt32(4);
            item.PrecioUnitario = reader.GetDecimal(5);
            return item;
        }

        // READ: consulta el inventario para mostrarlo en la tabla.
        public List<EntidadProducto> Listar()
        {
            List<EntidadProducto> items = new List<EntidadProducto>();
            using (SqlConnection conexion = CrearConexion())
            using (SqlCommand comando = new SqlCommand("SELECT id_producto, codigo, producto, categoria, stock, precio_unitario FROM dbo.Producto ORDER BY id_producto DESC", conexion))
            {
                conexion.Open();
                using (SqlDataReader reader = comando.ExecuteReader())
                    while (reader.Read()) items.Add(Leer(reader));
            }
            return items;
        }

        public EntidadProducto Obtener(int id)
        {
            using (SqlConnection conexion = CrearConexion())
            using (SqlCommand comando = new SqlCommand("SELECT id_producto, codigo, producto, categoria, stock, precio_unitario FROM dbo.Producto WHERE id_producto = @id", conexion))
            {
                comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
                conexion.Open();
                using (SqlDataReader reader = comando.ExecuteReader())
                    return reader.Read() ? Leer(reader) : null;
            }
        }

        private void AgregarParametros(SqlCommand comando, EntidadProducto item)
        {
            comando.Parameters.Add("@codigo", SqlDbType.VarChar, 20).Value = item.Codigo;
            comando.Parameters.Add("@producto", SqlDbType.VarChar, 100).Value = item.Nombre;
            comando.Parameters.Add("@categoria", SqlDbType.VarChar, 50).Value = item.Categoria;
            comando.Parameters.Add("@stock", SqlDbType.Int).Value = item.Stock;
            SqlParameter precio = comando.Parameters.Add("@precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = item.PrecioUnitario;
        }

        // CREATE: el identificador lo genera SQL Server.
        public void Crear(EntidadProducto item)
        {
            using (SqlConnection conexion = CrearConexion())
            using (SqlCommand comando = new SqlCommand("INSERT INTO dbo.Producto (codigo, producto, categoria, stock, precio_unitario) VALUES (@codigo, @producto, @categoria, @stock, @precio)", conexion))
            {
                AgregarParametros(comando, item);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // UPDATE: modifica solamente el producto seleccionado.
        public bool Actualizar(EntidadProducto item)
        {
            using (SqlConnection conexion = CrearConexion())
            using (SqlCommand comando = new SqlCommand("UPDATE dbo.Producto SET codigo=@codigo, producto=@producto, categoria=@categoria, stock=@stock, precio_unitario=@precio WHERE id_producto=@id", conexion))
            {
                AgregarParametros(comando, item);
                comando.Parameters.Add("@id", SqlDbType.Int).Value = item.IdProducto;
                conexion.Open();
                return comando.ExecuteNonQuery() == 1;
            }
        }

        // DELETE: elimina por clave primaria.
        public bool Eliminar(int id)
        {
            using (SqlConnection conexion = CrearConexion())
            using (SqlCommand comando = new SqlCommand("DELETE FROM dbo.Producto WHERE id_producto=@id", conexion))
            {
                comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
                conexion.Open();
                return comando.ExecuteNonQuery() == 1;
            }
        }
    }
}
