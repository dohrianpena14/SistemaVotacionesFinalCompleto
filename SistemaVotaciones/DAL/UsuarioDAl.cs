using Dapper;
using SistemaVotaciones.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SistemaVotaciones.DAL
{
    public class UsuarioDAL
    {
        public List<Usuario> ObtenerTodos()
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "SELECT * FROM Usuarios ORDER BY UsuarioId DESC";
                return con.Query<Usuario>(sql).ToList();
            }
        }

        public void Registrar(Usuario usuario)
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = @"INSERT INTO Usuarios
                (NombreCompleto, Matricula, Password, Curso, Seccion, Padron, Rol, YaVoto)
                VALUES
                (@NombreCompleto, @Matricula, @Password, @Curso, @Seccion, @Padron, @Rol, 0)";

                con.Execute(sql, usuario);
            }
        }

        public void Eliminar(int usuarioId)
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "DELETE FROM Usuarios WHERE UsuarioId = @UsuarioId";
                con.Execute(sql, new { UsuarioId = usuarioId });
            }
        }

        public Usuario Login(string matricula, string password)
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = @"SELECT * FROM Usuarios
                               WHERE Matricula = @Matricula
                               AND Password = @Password";

                return con.QueryFirstOrDefault<Usuario>(
                    sql,
                    new { Matricula = matricula, Password = password }
                );
            }
        }

        public int ContarUsuarios()
        {
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string sql = "SELECT COUNT(*) FROM Usuarios";
                return con.QueryFirstOrDefault<int>(sql);
            }
        }
    }
}