using library.EN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace library.CAD
{
    public class ValoracionCAD
    {
        private string sCon = ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString();

        // Inserta una nueva valoracion en la base de datos
        public bool CreateValoracion(ValoracionEN valoracion)
        {
            SqlConnection c = new SqlConnection(sCon);
            try
            {
                c.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Valoracion (idUsuario, idBillete, puntuacion, comentario) VALUES (@idUsuario, @idBillete, @puntuacion, @comentario)", c);
                cmd.Parameters.AddWithValue("@idUsuario", valoracion.Idusuario);
                cmd.Parameters.AddWithValue("@idBillete", valoracion.Idbillete);
                cmd.Parameters.AddWithValue("@puntuacion", valoracion.Puntuacion);
                cmd.Parameters.AddWithValue("@comentario", valoracion.Comentario);

                cmd.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                c.Close();
            }
        }

        // Busca y devuelve una valoracion segun su ID
        public ValoracionEN ReadValoracion(int idValoracion)
        {
            ValoracionEN valoracion = null;
            SqlConnection c = new SqlConnection(sCon);
            try
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Valoracion WHERE idValoracion = @id", c);
                cmd.Parameters.AddWithValue("@id", idValoracion);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    valoracion = new ValoracionEN();
                    valoracion.Idvaloracion = Convert.ToInt32(dr["idValoracion"]);
                    valoracion.Idusuario = Convert.ToInt32(dr["idUsuario"]);
                    valoracion.Idbillete = Convert.ToInt32(dr["idBillete"]);
                    valoracion.Puntuacion = Convert.ToInt32(dr["puntuacion"]);
                    valoracion.Comentario = dr["comentario"].ToString();
                }
            }
            finally
            {
                c.Close();
            }
            return valoracion;
        }

        // Modifica la puntuacion y el comentario de una valoracion existente
        public bool UpdateValoracion(ValoracionEN valoracion)
        {
            SqlConnection c = new SqlConnection(sCon);
            try
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Valoracion SET puntuacion=@puntuacion, comentario=@comentario WHERE idValoracion=@id", c);
                cmd.Parameters.AddWithValue("@id", valoracion.Idvaloracion);
                cmd.Parameters.AddWithValue("@puntuacion", valoracion.Puntuacion);
                cmd.Parameters.AddWithValue("@comentario", valoracion.Comentario);
                
                cmd.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                c.Close();
            }
        }

        // Elimina una valoracion de la base de datos
        public bool DeleteValoracion(ValoracionEN valoracion)
        {
            SqlConnection c = new SqlConnection(sCon);
            try
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Valoracion WHERE idValoracion=@id", c);
                cmd.Parameters.AddWithValue("@id", valoracion.Idvaloracion);

                cmd.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                c.Close();
            }
        }
    }
}
