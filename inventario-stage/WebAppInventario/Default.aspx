<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppInventario.InventarioPage" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Inventario | Control de productos</title>
    <link href="Content/inventario.css" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
    <header class="topbar"><div class="brand"><span class="brand-icon" aria-hidden="true">▦</span> Inventario<span class="brand-dot">.</span></div><span class="topbar-note">CONTROL DE PRODUCTOS</span></header>
    <main class="container">
        <div class="page-heading"><div><p class="eyebrow">MI NEGOCIO / INVENTARIO</p><h1>Todo en orden.</h1><p class="subtitle">Administra tus productos, existencias y precios en un solo lugar.</p></div><span class="tag">Panel de inventario</span></div>
        <section class="stats" aria-label="Resumen del inventario">
            <div class="stat"><span class="stat-label">Productos registrados</span><asp:Label ID="lblProductos" runat="server" CssClass="stat-value" Text="0" /><span class="stat-note">Referencias en tu catálogo</span></div>
            <div class="stat"><span class="stat-label">Unidades disponibles</span><asp:Label ID="lblUnidades" runat="server" CssClass="stat-value" Text="0" /><span class="stat-note">Stock total del negocio</span></div>
            <div class="stat stat-blue"><span class="stat-label">Valor del inventario</span><asp:Label ID="lblValor" runat="server" CssClass="stat-value" Text="$ 0.00" /><span class="stat-note">Stock × precio unitario</span></div>
        </section>
        <asp:Label ID="lblMensaje" runat="server" Visible="false" EnableViewState="false" role="status" />
        <div class="workspace">
            <section class="card editor">
                <p class="eyebrow">DATOS DEL PRODUCTO</p><asp:Label ID="lblTituloFormulario" runat="server" Text="Nuevo producto" CssClass="card-title" />
                <p class="form-note">Completa todos los campos para guardar.</p>
                <asp:Label runat="server" AssociatedControlID="txtCodigo" Text="Código" /><asp:TextBox ID="txtCodigo" runat="server" MaxLength="20" placeholder="Ej. PRD-001" />
                <asp:Label runat="server" AssociatedControlID="txtProducto" Text="Producto" /><asp:TextBox ID="txtProducto" runat="server" MaxLength="100" placeholder="Nombre del producto" />
                <asp:Label runat="server" AssociatedControlID="txtCategoria" Text="Categoría" /><asp:TextBox ID="txtCategoria" runat="server" MaxLength="50" placeholder="Ej. Alimentos" />
                <div class="field-row"><div><asp:Label runat="server" AssociatedControlID="txtStock" Text="Stock" /><asp:TextBox ID="txtStock" runat="server" MaxLength="10" placeholder="0" inputmode="numeric" /></div><div><asp:Label runat="server" AssociatedControlID="txtPrecio" Text="Precio unitario ($)" /><asp:TextBox ID="txtPrecio" runat="server" MaxLength="12" placeholder="0.00" inputmode="decimal" /></div></div>
                <p class="input-help">Usa punto o coma para los decimales, sin separador de miles.</p>
                <asp:Button ID="btnGuardar" runat="server" Text="+ Registrar producto" CssClass="button primary" OnClick="Guardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Limpiar formulario" CssClass="button secondary" OnClick="Cancelar_Click" CausesValidation="false" />
            </section>
            <section class="card catalog">
                <div class="catalog-heading"><div><p class="eyebrow">CATÁLOGO</p><h2>Tus productos</h2></div><asp:Button ID="btnActualizar" runat="server" Text="Actualizar listado" CssClass="button refresh" OnClick="Actualizar_Click" CausesValidation="false" /></div>
                <div class="table-scroll">
                    <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="false" DataKeyNames="IdProducto" CssClass="product-table" GridLines="None" OnRowCommand="Productos_RowCommand" OnRowDataBound="Productos_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="IdProducto" HeaderText="ID" />
                            <asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
                            <asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
                            <asp:BoundField DataField="Categoria" HeaderText="Categoría" HtmlEncode="true" />
                            <asp:BoundField DataField="Stock" HeaderText="Stock" />
                            <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio unit." DataFormatString="{0:C2}" HtmlEncode="true" />
                            <asp:TemplateField HeaderText="Acciones"><ItemTemplate><div class="row-actions"><asp:LinkButton ID="lnkEditar" runat="server" Text="Editar" CssClass="action edit" CommandName="EditarProducto" CommandArgument='<%# Eval("IdProducto") %>' CausesValidation="false" /><asp:LinkButton ID="lnkEliminar" runat="server" Text="Eliminar" CssClass="action delete" CommandName="EliminarProducto" CommandArgument='<%# Eval("IdProducto") %>' CausesValidation="false" OnClientClick="return confirm('¿Eliminar este producto del inventario? Esta acción no se puede deshacer.');" /></div></ItemTemplate></asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate><div class="empty-state"><span class="empty-icon" aria-hidden="true">▦</span><h3>Tu inventario empieza aquí</h3><p>Registra tu primer producto con el formulario.</p></div></EmptyDataTemplate>
                    </asp:GridView>
                </div>
                <div class="table-footer">Selecciona Editar para modificar un producto o Eliminar para retirarlo.</div>
            </section>
        </div>
        <footer>Inventario del negocio <span>Mateo Simbaña · Examen 1</span></footer>
    </main>
</form>
</body>
</html>
