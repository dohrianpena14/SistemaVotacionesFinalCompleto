namespace SistemaVotaciones.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string NombreCompleto { get; set; }
        public string Matricula { get; set; }
        public string Password { get; set; }
        public string Curso { get; set; }
        public string Seccion { get; set; }
        public string Padron { get; set; }
        public string Rol { get; set; }
        public bool YaVoto { get; set; }
    }
}