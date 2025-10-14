using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.DTOs
{
    public class CometarioCreacionDTO
    {
        [Required]
        public required string Cuerpo { get; set; }
    }
}
