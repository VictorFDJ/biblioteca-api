using BibliotecaApi.DTOs;

namespace BibliotecaApi.Servicios
{
    public interface IServicioHash
    {
        ResultadoHashDTO Hash(string input);
        ResultadoHashDTO Hash(string input, byte[] sal);
    }
}