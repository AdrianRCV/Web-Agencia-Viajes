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
    internal class ReclamacionesCAD
    {
        private string sCon = ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString();

        //Realiza la inserción física en la tabla de SQL Server, asegurando que se guarde el vínculo entre usuario y el billete afectado
        public void Create(ReclamacionesEN en)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();

                    string query = "INSERT INTO Reclamaciones (descripcion, usuarioDNI, billeteId) VALUES (@desc, @dni, @bid)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@desc", en.Descripcion);
                    cmd.Parameters.AddWithValue("@dni", en.UsuarioDNI);
                    cmd.Parameters.AddWithValue("@bid", en.BilleteId);

                    cmd.ExecuteNonQuery();
                }
            } catch (Exception ex)
            {
                throw ex;
            }
        }

        //Ejecuta una consulta SELECT, filtra y recupera una lista de reclamaciones que contengan una palabra específica en su descripción.
        public List<ReclamacionesEN> SearchByWord(string word)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(sCon))
                {
                    con.Open();
                    string query = "SELECT * FROM Reclamaciones WHERE descripcion LIKE @word";
                    SqlCommand cmd = new SqlCommand(query, con);

                    string searchPattern = string.Concat("%", word, "%");
                    cmd.Parameters.AddWithValue("@word", searchPattern);
                    SqlDataReader dr = cmd.ExecuteReader();

                    List<ReclamacionesEN> res = new List<ReclamacionesEN>();
                    while (dr.Read())
                    {
                        ReclamacionesEN r = new ReclamacionesEN();
                        r.Descripcion = dr["descripcion"].ToString();
                        res.Add(r);
                    }
                    return res;
                }
            } catch (Exception ex) { throw ex; }
        }
    }
}
