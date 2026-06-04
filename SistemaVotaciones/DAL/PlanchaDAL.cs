using Dapper;
using SistemaVotaciones.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SistemaVotaciones.DAL
{
    public class PlanchaDAL
    {
        public List<Plancha> ObtenerTodas()
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "SELECT * FROM Planchas ORDER BY PlanchaId DESC";
                return con.Query<Plancha>(sql).ToList();
            }
        }

        public void Registrar(Plancha plancha)
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = @"INSERT INTO Planchas (Nombre, Votos)
                               VALUES (@Nombre, 0)";

                con.Execute(sql, plancha);
            }
        }

        public void Eliminar(int planchaId)
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                con.Open();

                string sqlCandidatos =
                    "DELETE FROM Candidatos WHERE PlanchaId = @PlanchaId";

                con.Execute(sqlCandidatos, new { PlanchaId = planchaId });

                string sqlPlancha =
                    "DELETE FROM Planchas WHERE PlanchaId = @PlanchaId";

                con.Execute(sqlPlancha, new { PlanchaId = planchaId });
            }
        }

        public int ContarPlanchas()
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "SELECT COUNT(*) FROM Planchas";
                return con.QueryFirstOrDefault<int>(sql);
            }
        }
    }
}