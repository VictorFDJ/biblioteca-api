using BibliotecaApi.Servicios;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers
{
    [Route("api/seguridad")]
    [ApiController]
    public class SeguridadController : ControllerBase
    {
        private IDataProtector protector;
        private ITimeLimitedDataProtector protectorLimitado;
        private readonly IServicioHash servicioHash;

        public SeguridadController(IDataProtectionProvider dataProtectionProvider, IServicioHash servicioHash)
        {
            protector = dataProtectionProvider.CreateProtector("SeguridadController");
            protectorLimitado = protector.ToTimeLimitedDataProtector();
            this.servicioHash = servicioHash;
        }
        [HttpGet("hash")]
        public ActionResult Hash(string textoPlano)
        {
            var hash1 = servicioHash.Hash(textoPlano);
            var hash2 = servicioHash.Hash(textoPlano);
            var hash3 = servicioHash.Hash(textoPlano, hash2.Sal);

            var resultado = new { textoPlano, hash1, hash3 };
            return Ok(resultado);


        }




        [HttpGet("encriptar-limitado")]
        public ActionResult EncriptarPorTiempo(string textoPlano)
        {
            string textoCifrado = protectorLimitado.Protect(textoPlano, lifetime: TimeSpan.FromSeconds(30));

            return Ok(new { textoCifrado });
        }
        [HttpGet("desencriptar-limitado")]
        public ActionResult DesencriptarPorTiempo(string textCifrado)
        {
            string textoPlano = protector.Unprotect(textCifrado);
            return Ok(new { textoPlano });
        }




        [HttpGet("encriptar")]
        public ActionResult Encriptar(string textoPlano)
        {
            string textoCifrado = protector.Protect(textoPlano);

            return Ok(new { textoCifrado });
        }
        [HttpGet("desencriptar")]
        public ActionResult Desencriptar(string textCifrado)
        {
            string textoPlano = protector.Unprotect(textCifrado);
            return Ok(new { textoPlano });
        }

    }
  

}
