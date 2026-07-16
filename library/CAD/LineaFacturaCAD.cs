using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using library.EN;

namespace library.CAD
{
    internal class LineaFacturaCAD
    {
        private string sCon = ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString();

        //Realiza la operacion INSERT en la tabla correspondiente.
        public void Create(LineaFacturaEN en)
        {
            try
            {
                using (SqlConnection con = new SqlConnection())
                {
                    con.Open();

                    string query = "INSERT INTO LineaFactura (facturaId, billeteId) VALUES (@factId, @billId)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@factId", en.FacturaId);
                    cmd.Parameters.AddWithValue("@billId", en.BilleteId);

                    cmd.ExecuteNonQuery();
                }
            } catch (SqlException ex)
            {
                throw new Exception("Error al insertar la línea de factura: " + ex.Message);
            }
        }

        //Permite recuperar todas las líneas de una factura específica
        public List<LineaFacturaEN> ReadByFactura(int facturaId)
        {
            List<LineaFacturaEN> lista = new List<LineaFacturaEN>();
            try
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();
                    string query = "SELECT * FROM LineaFactura WHERE facturaId = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", facturaId);

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        LineaFacturaEN en = new LineaFacturaEN();
                        en.FacturaId = (int)dr["facturaId"];
                        en.BilleteId = (int)dr["billeteId"];
                        lista.Add(en);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al leer las líneas de factura: " + ex.Message);
            }
            return lista;
        }
    }
}
