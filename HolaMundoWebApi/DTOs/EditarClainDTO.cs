using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.DTOs
{
    public class EditarClainDTO
    {
        [EmailAddress]
        [Required]
        public required string Email { get; set; }
    }
}
