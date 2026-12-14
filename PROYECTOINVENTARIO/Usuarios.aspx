<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="PROYECTOINVENTARIO.Usuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Catálogo de usuarios</title>
     <link rel="stylesheet" type="text/css" href="/css/estilos.css" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="pagina">
            <div class="contenedor">
                <header class="encabezado">
                    <h1>Catálogo de Usuarios</h1>
                    <p>Administra los usuarios de forma sencilla.</p>
                </header>
                <section class="tarjeta">
                    <div class="tabla-contenedor">
                        <asp:GridView runat="server" ID="GridView1" CssClass="grid-productos" HeaderStyle-CssClass="grid-encabezado" RowStyle-CssClass="grid-fila"></asp:GridView>
                    </div>
                    <div class="formulario">
                        <div class="campo">
                            <asp:Label ID="lblid" Text="ID del usuario" AssociatedControlID="txtid" runat="server"></asp:Label>
                            <asp:TextBox ID="txtid" runat="server"></asp:TextBox>
                        </div>
                        <div class="campo">
                            <asp:Label ID="lblnombre" Text="Nombre" AssociatedControlID="txtnombre" runat="server"></asp:Label>
                            <asp:TextBox ID="txtnombre" runat="server"></asp:TextBox>
                        </div>
                        <div class="campo">
                            <asp:Label ID="lblcorreo" Text="Correo" AssociatedControlID="txtcorreo" runat="server"></asp:Label>
                            <asp:TextBox ID="txtcorreo" runat="server"></asp:TextBox>
                        </div>
                        <div class="campo">
                            <asp:Label ID="lbltel" Text="Teléfono" AssociatedControlID="Txttel" runat="server"></asp:Label>
                            <asp:TextBox ID="Txttel" runat="server"></asp:TextBox>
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
