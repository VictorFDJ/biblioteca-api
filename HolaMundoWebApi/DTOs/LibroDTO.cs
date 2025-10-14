using BibliotecaApi.Entidades;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.DTOs
{
    public class LibroDTO
    {
        public int Id { get; set; }
       
        public required string Titulo { get; set; }

        
    }
}
