using SistemaVotaciones.DAL;
using SistemaVotaciones.Models;
using SistemaVotaciones.DAL;
using System.Collections.Generic;

namespace SistemaVotaciones.BLL
{
    public class UsuarioBLL
    {
        private UsuarioDAL dal = new UsuarioDAL();

        public List<Usuario> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }

        public void Registrar(Usuario usuario)
        {
            dal.Registrar(usuario);
        }

        public void Eliminar(int usuarioId)
        {
            dal.Eliminar(usuarioId);
        }

        public Usuario Login(string matricula, string password)
        {
            return dal.Login(matricula, password);
        }

        public int ContarUsuarios()
        {
            return dal.ContarUsuarios();
        }
    }
}