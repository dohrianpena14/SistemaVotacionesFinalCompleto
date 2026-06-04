using System.Configuration;

namespace SistemaVotaciones.DAL
{
    public static class Conexion
    {
        public static string CadenaConexion
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["cn"]
                    .ConnectionString;
            }
        }
    }
}