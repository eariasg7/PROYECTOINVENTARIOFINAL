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
    public partial class Tecnicos : System.Web.UI.Page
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
                using (SqlCommand cmd = new SqlCommand("SELECT *  FROM Tecnicos"))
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
                SqlCommand comando = new SqlCommand("INSERT INTO Tecnicos VALUES('" + txtnombre.Text + "', '" + txtespecial.Text + "')", conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                txtnombre.Text = "";
                txtespecial.Text = "";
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
                SqlCommand comando = new SqlCommand("DELETE FROM Tecnicos WHERE TecnicoID = " + txtid.Text, conexion);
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

                using (SqlConnection conexion = new SqlConnection(s))
                {
                    conexion.Open();

                    string sql = @"UPDATE Tecnicos SET NOMBRE = @nombre, ESPECIALIDAD = @especialidad WHERE TecnicoID = @id";

                    using (SqlCommand comando = new SqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@nombre", txtnombre.Text);
                        comando.Parameters.AddWithValue("@especialidad", txtespecial.Text);
                        comando.Parameters.AddWithValue("@id", int.Parse(txtid.Text));

                        comando.ExecuteNonQuery();
                    }
                }

                LlenarGrid();
            }
            catch (Exception ex)
            {

            }
        }
    }
}