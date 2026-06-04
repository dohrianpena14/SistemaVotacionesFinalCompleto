namespace SistemaVotaciones.Models
{
    public class Candidato
    {
        public int CandidatoId { get; set; }
        public int PlanchaId { get; set; }
        public string NombreCompleto { get; set; }
        public string Matricula { get; set; }
        public string Puesto { get; set; }
        public int Orden { get; set; }
    }
}