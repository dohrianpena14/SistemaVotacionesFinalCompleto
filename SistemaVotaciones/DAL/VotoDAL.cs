using Dapper;
using System;
using System.Data.SqlClient;

namespace SistemaVotaciones.DAL
{
    public class VotoDAL
    {
        public void RegistrarVoto(int usuarioId, int? planchaId)
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                con.Open();

                string sqlVoto = @"
                    INSERT INTO Votos (UsuarioId, PlanchaId, FechaHora)
                    VALUES (@UsuarioId, @PlanchaId, @FechaHora)";

                con.Execute(sqlVoto, new
                {
                    UsuarioId = usuarioId,
                    PlanchaId = planchaId,
                    FechaHora = DateTime.Now
                });

                string sqlUsuario = @"
                    UPDATE Usuarios
                    SET YaVoto = 1
                    WHERE UsuarioId = @UsuarioId";

                con.Execute(sqlUsuario, new { UsuarioId = usuarioId });

                if (planchaId != null)
                {
                    string sqlPlancha = @"
                        UPDATE Planchas
                        SET Votos = Votos + 1
                        WHERE PlanchaId = @PlanchaId";

                    con.Execute(sqlPlancha, new { PlanchaId = planchaId });
                }
            }
        }

        public int ContarVotos()
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "SELECT COUNT(*) FROM Votos";
                return con.QueryFirstOrDefault<int>(sql);
            }
        }

        public int ContarNulos()
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "SELECT COUNT(*) FROM Votos WHERE PlanchaId IS NULL";
                return con.QueryFirstOrDefault<int>(sql);
            }
        }
    }
}