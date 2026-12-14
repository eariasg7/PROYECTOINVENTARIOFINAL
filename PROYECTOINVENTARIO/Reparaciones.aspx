<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="PROYECTOINVENTARIO.Reparaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Catálogo de reparaciones</title>
     <link rel="stylesheet" type="text/css" href="/css/estilos.css" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="pagina">
            <div class="contenedor">
                <header class="encabezado">
                    <h1>Catálogo de Reparaciones</h1>
                    <p>Administra las reparaciones de los equipos de tu inventario de forma sencilla.</p>
                </header>
                <section class="tarjeta">
                    <div class="tabla-contenedor">
                        <asp:GridView runat="server" ID="GridView1" CssClass="grid-productos" HeaderStyle-CssClass="grid-encabezado" RowStyle-CssClass="grid-fila"></asp:GridView>
                    </div>
                    <div class="formulario">
                      <div class="campo">
                            <asp:Label ID="lblRep" Text="ID de la reparación" AssociatedControlID="txtIdRep" runat="server"></asp:Label>
                            <asp:TextBox ID="txtIdRep" runat="server"></asp:TextBox>
                        </div>
                        <div class="campo">
                            <asp:Label ID="lblid" Text="ID del equipo" AssociatedControlID="txtid" runat="server"></asp:Label>
                            <asp:TextBox ID="txtid" runat="server"></asp:TextBox>
                        </div>
                        <div class="campo">
                            <asp:Label ID="lblestado" Text="Estado de la Reparacion" AssociatedControlID="txtestado" runat="server"></asp:Label>
                            <asp:TextBox ID="txtestado" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="acciones">
                        <asp:Button ID="btnagregar" CssClass="boton boton-agregar" Text="Agregar" runat="server" OnClick="btnagregar_Click" />
                        <asp:Button ID="btnborrar" CssClass="boton boton-borrar" Text="Borrar" runat="server" OnClick="btnborrar_Click" />
                        <asp:Button ID="btnmodificar" CssClass="boton boton-modificar" Text="Modificar" runat="server" OnClick="btnmodificar_Click" />
                    </div>
                </section>
            </div>
        </main>
    </form>
</body>
</html>
