using System;

namespace SistemaVotaciones.Models
{
    public class Voto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int? PlanchaId { get; set; }
        public DateTime FechaHora { get; set; }
    }
}