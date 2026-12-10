using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROYECTOINVENTARIO
{
    public partial class Asignaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT a.AsignacionID, e.TipoEquipo as Equipo, t.NOMBRE AS TECNICO, a.FechaAsignacion FROM Reparaciones as r " +
                    "JOIN Asignaciones as a ON r.ReparacionID = a.ReparacionID " +
                    "JOIN Tecnicos as t ON a.TECNICOID = t.TECNICOID " +
                    "JOIN Equipos as e ON e.EQUIPOID = r.EQUIPOID"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                        }
                    }
                }
            }
        }

        protected void btnagregar_Click(object sender, EventArgs e)
        {

            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();
                SqlCommand comando = new SqlCommand("INSERT INTO Asignaciones VALUES('" + txtid.Text + "', '" + txtnombre.Text + "', SYSDATETIME())", conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                txtnombre.Text = "";
                txtid.Text = "";
                txtid.Focus();
                txtid.Text = "";
                LlenarGrid();
            }
            catch (Exception)
            {

              
            }
            
        }

        protected void btnborrar_Click(object sender, EventArgs e)
        {

            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();
                SqlCommand comando = new SqlCommand("DELETE FROM Asignaciones WHERE AsignacionID = " + txtAsgid.Text, conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                LlenarGrid();
            }
            catch (Exception)
            {

            }
           
        }

        protected void btnmodificar_Click(object sender, EventArgs e)
        {
            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();
                SqlCommand comando = new SqlCommand("UPDATE Asignaciones SET TecnicoID = '" + txtnombre.Text + "', EquipoID = '" + txtid.Text + "', FechaAsignacion = SYSDATETIME() WHERE AsignacionID = " + txtAsgid.Text, conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                LlenarGrid();
            }
            catch (Exception)
            {

            }
            
        }
    }
}