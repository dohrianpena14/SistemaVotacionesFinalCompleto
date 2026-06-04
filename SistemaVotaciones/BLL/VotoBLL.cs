using SistemaVotaciones.DAL;
using SistemaVotaciones.DAL;

namespace SistemaVotaciones.BLL
{
    public class VotoBLL
    {
        private VotoDAL dal = new VotoDAL();

        public void RegistrarVoto(int usuarioId, int? planchaId)
        {
            dal.RegistrarVoto(usuarioId, planchaId);
        }

        public int ContarVotos()
        {
            return dal.ContarVotos();
        }

        public int ContarNulos()
        {
            return dal.ContarNulos();
        }
    }
}