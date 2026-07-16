using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using library.EN;

namespace library.CAD
{
    public class FacturaCAD
    {
        private string sCon = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;

        //Abre una conexion con SQL Server y ejecuta un INSERT para guardar datos.
        public int Create(FacturaEN en)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                string query = "INSERT INTO Factura (FechaEmision, Total, IdUsuario) VALUES (@f, @t, @u); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@f", en.Fecha);
                cmd.Parameters.AddWithValue("@t", en.Total);
                cmd.Parameters.AddWithValue("@u", en.UsuarioID);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        //Permite insertar una linea de factura con sus respectivos datos.
        public void InsertarLinea(int idFactura, int idBillete, float precio)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                string query = "INSERT INTO LineaFactura (IdFactura, IdBillete, PrecioCompra, Cantidad) VALUES (@if, @ib, @p, @c)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@if", idFactura);
                cmd.Parameters.AddWithValue("@ib", idBillete);
                cmd.Parameters.AddWithValue("@p", precio);
                cmd.Parameters.AddWithValue("@c", 1);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
           
        //Permite acceder al historial de facturas 
        public List<FacturaEN> ReadAll(int idUsuario)
        {
            List<FacturaEN> lista = new List<FacturaEN>();
            using (SqlConnection con = new SqlConnection(sCon))
            {
                string query = "SELECT * FROM Factura WHERE IdUsuario = @uid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@uid", idUsuario);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        FacturaEN f = new FacturaEN();
                        f.Id = Convert.ToInt32(reader["IdFactura"]);
                        f.Fecha = Convert.ToDateTime(reader["FechaEmision"]);
                        f.UsuarioID = Convert.ToInt32(reader["IdUsuario"]);
                        f.Total = Convert.ToSingle(reader["Total"]);
                        lista.Add(f);
                    }
                }
            }
            return lista;
        }
    }
}