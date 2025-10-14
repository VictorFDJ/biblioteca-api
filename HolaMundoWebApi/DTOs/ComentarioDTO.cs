using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.DTOs
{
    public class ComentarioDTO
    {
        public Guid Id { get; set; }
        public required string Cuerpo { get; set; }
        public DateTime fechaPublicacion { get; set; }
        public required string UsuarioID { get; set; }
        public required string UsuarioEmail { get; set; }
    }
}
