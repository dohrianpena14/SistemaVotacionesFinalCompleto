using SistemaVotaciones.DAL;
using SistemaVotaciones.Models;
using System.Collections.Generic;

namespace SistemaVotaciones.BLL
{
    public class PlanchaBLL
    {
        private PlanchaDAL dal = new PlanchaDAL();

        public List<Plancha> ObtenerTodas()
        {
            return dal.ObtenerTodas();
        }

        public void Registrar(Plancha plancha)
        {
            dal.Registrar(plancha);
        }

        public void Eliminar(int planchaId)
        {
            dal.Eliminar(planchaId);
        }

        public int ContarPlanchas()
        {
            return dal.ContarPlanchas();
        }
    }
}