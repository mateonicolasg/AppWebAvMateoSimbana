using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntidadProducto = EntityLayer.Inventario.Producto;

namespace WebAppInventario
{
    public partial class InventarioPage : Page
    {
        private readonly BLL.Inventario.Producto negocio = new BLL.Inventario.Producto();

        // El ID se conserva en ViewState y no se toma de un campo editable.
        private int IdSeleccionado
        {
            get { return ViewState["IdProducto"] == null ? 0 : (int)ViewState["IdProducto"]; }
            set { ViewState["IdProducto"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) CargarListadoSeguro();
        }

        private void CargarListado()
        {
            List<EntidadProducto> items = negocio.Listar();
            gvProductos.DataSource = items;
            gvProductos.DataBind();
            if (gvProductos.HeaderRow != null) gvProductos.HeaderRow.TableSection = TableRowSection.TableHeader;
            long unidades = 0;
            decimal valor = 0;
            foreach (EntidadProducto item in items)
            {
                unidades += item.Stock;
                valor += item.Stock * item.PrecioUnitario;
            }
            lblProductos.Text = items.Count.ToString();
            lblUnidades.Text = unidades.ToString("N0");
            lblValor.Text = valor.ToString("C2");
        }

        private void CargarListadoSeguro()
        {
            try { CargarListado(); }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                int stock;
                decimal precio;
                if (!int.TryParse(txtStock.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out stock))
                    throw new ArgumentException("Ingresa un stock entero mayor o igual a cero.");
                string textoPrecio = txtPrecio.Text.Trim().Replace(',', '.');
                if (!decimal.TryParse(textoPrecio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out precio))
                    throw new ArgumentException("Ingresa un precio válido, por ejemplo 12.50.");
                EntidadProducto item = new EntidadProducto();
                item.IdProducto = IdSeleccionado;
                item.Codigo = txtCodigo.Text;
                item.Nombre = txtProducto.Text;
                item.Categoria = txtCategoria.Text;
                item.Stock = stock;
                item.PrecioUnitario = precio;
                bool editando = IdSeleccionado > 0;
                if (editando) negocio.Actualizar(item); else negocio.Crear(item);
                LimpiarFormulario();
                MostrarMensaje(editando ? "Producto actualizado correctamente." : "Producto registrado correctamente.", false);
                // Un fallo al refrescar no debe presentarse como fallo al guardar.
                CargarListadoSeguro();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void Productos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditarProducto" && e.CommandName != "EliminarProducto") return;
            try
            {
                int id = Convert.ToInt32(e.CommandArgument, CultureInfo.InvariantCulture);
                if (e.CommandName == "EditarProducto")
                {
                    EntidadProducto item = negocio.Obtener(id);
                    IdSeleccionado = item.IdProducto;
                    txtCodigo.Text = item.Codigo;
                    txtProducto.Text = item.Nombre;
                    txtCategoria.Text = item.Categoria;
                    txtStock.Text = item.Stock.ToString(CultureInfo.InvariantCulture);
                    txtPrecio.Text = item.PrecioUnitario.ToString("0.00", CultureInfo.InvariantCulture);
                    lblTituloFormulario.Text = "Editar producto #" + item.IdProducto;
                    btnGuardar.Text = "Guardar cambios";
                    btnCancelar.Text = "Cancelar edición";
                    txtCodigo.Focus();
                }
                else
                {
                    negocio.Eliminar(id);
                    if (IdSeleccionado == id) LimpiarFormulario();
                    MostrarMensaje("Producto eliminado correctamente.", false);
                    CargarListadoSeguro();
                }
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void Productos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            EntidadProducto item = (EntidadProducto)e.Row.DataItem;
            e.Row.Cells[4].CssClass = item.Stock == 0 ? "stock-zero" : "stock-ok";
        }

        protected void Cancelar_Click(object sender, EventArgs e) { LimpiarFormulario(); }
        protected void Actualizar_Click(object sender, EventArgs e) { CargarListadoSeguro(); }

        private void LimpiarFormulario()
        {
            IdSeleccionado = 0;
            txtCodigo.Text = txtProducto.Text = txtCategoria.Text = txtStock.Text = txtPrecio.Text = "";
            lblTituloFormulario.Text = "Nuevo producto";
            btnGuardar.Text = "+ Registrar producto";
            btnCancelar.Text = "Limpiar formulario";
        }

        private void MostrarMensaje(string mensaje, bool error)
        {
            lblMensaje.Text = Server.HtmlEncode(mensaje);
            lblMensaje.CssClass = error ? "message error" : "message success";
            lblMensaje.Visible = true;
        }

        private void MostrarError(Exception ex)
        {
            if (ex is ArgumentException) MostrarMensaje(ex.Message, true);
            else
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MostrarMensaje(ex is SqlException ? "No se pudo completar la operación en la base de datos. Revisa la conexión y vuelve a intentarlo." : "No se pudo completar la operación. Vuelve a intentarlo.", true);
            }
        }
    }
}
