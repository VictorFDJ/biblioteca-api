using BibliotecaApi.Entidades;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace BibliotecaApi.Servicios
{
    public class ServiciosUsuarios : IServiciosUsuarios
    {
        private readonly UserManager<Usuario> userManager;
        private readonly IHttpContextAccessor httpContextAccessor;

        public ServiciosUsuarios(UserManager<Usuario> userManager, IHttpContextAccessor httpContextAccessor)
        {
            this.userManager = userManager;
            this.httpContextAccessor = httpContextAccessor;
        }
        public async Task<Usuario?> ObtenerUsuario()
        {

            //var emailClaim = httpContextAccessor.HttpContext!.User.Claims
            //    .Where(x => x.Type == "email")
            //    .FirstOrDefault();

            var emailClaim = httpContextAccessor.HttpContext!.User.Claims
            .FirstOrDefault(x => x.Type == ClaimTypes.Email); // ClaimTypes.Email es "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"

            if (emailClaim is null)
            {
                return null;
            }
            var email = emailClaim.Value;
            return await userManager.FindByEmailAsync(email);
        }
    }
}
