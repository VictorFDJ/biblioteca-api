using AutoMapper;
using BibliotecaApi.Datos;
using BibliotecaApi.DTOs;
using BibliotecaApi.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/libros")]
    [Authorize(Policy = "esadmin")]
    public class LibrosController : ControllerBase
    {
        private readonly ITimeLimitedDataProtector protectorLimitadoPorTiempo;
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;

        public LibrosController(ApplicationDbContext context, IMapper mapper, IDataProtectionProvider dataProtectionProvider)
        {
            protectorLimitadoPorTiempo = dataProtectionProvider.CreateProtector("LibroController")
            .ToTimeLimitedDataProtector();
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet("listado/obtener-token")]
        [AllowAnonymous]

        public ActionResult ObtenerTokenListado()
        {

            var textPlano = Guid.NewGuid().ToString();
            var token = protectorLimitadoPorTiempo.Protect(textPlano, lifetime: TimeSpan.FromSeconds(30));
            var url = Url.RouteUrl("ObtenerListadoLibroUsuarioUsandoToken", new { token }, "https");
            return Ok(new { url });


        }
        [HttpGet("listado/{token}", Name = "ObtenerListadoLibroUsuarioUsandoToken")]
        [AllowAnonymous]
        public async Task<ActionResult> ObtenerListadoUsandoToken(string token)
        {
            try
            {
                protectorLimitadoPorTiempo.Unprotect(token);
            }
            catch
            {
                ModelState.AddModelError(nameof(token), "El token ha expirado");
                return ValidationProblem();
            }

            var libros = await context.Libros.ToListAsync();
            var libroDTO = mapper.Map<IEnumerable<LibroDTO>>(libros);
            return Ok(libroDTO);

        }




        [HttpGet]
        public async Task<IEnumerable<LibroDTO>> Get()
        {
            var libros = await context.Libros.ToListAsync();
            var libroDTO = mapper.Map<IEnumerable<LibroDTO>>(libros);
            return libroDTO;
        }

        [HttpGet("{id:int}", Name = "ObtenerRegistrol")]
        public async Task<ActionResult<LibroConAutorDTO>> Get(int id)
        {
            var libro = await context.Libros.
            Include(x => x.Autores)
            .ThenInclude(x => x.Autor)
            .FirstOrDefaultAsync(x => x.Id == id);

            if (libro is null)
            {
                return NotFound();
            }
            var libroDTO = mapper.Map<LibroConAutorDTO>(libro);
            return libroDTO;
        }

        [HttpPost]
        public async Task<ActionResult> Post(LibroCreacionDTO libroCreacionDTO)
        {
            if (libroCreacionDTO.AutoresId is null || libroCreacionDTO.AutoresId.Count == 0)
            {
                ModelState.AddModelError(nameof(libroCreacionDTO.AutoresId), "No se puede crear un libro sin autores");
                return ValidationProblem();
            }

            var autoresIdExisten = await context.Autores.
                Where(x => libroCreacionDTO.AutoresId.Contains(x.Id))
                .Select(x => x.Id).ToListAsync();

            if(autoresIdExisten.Count != libroCreacionDTO.AutoresId.Count)
            {
                var autoresNoExisten = libroCreacionDTO.AutoresId.Except(autoresIdExisten);
                var autoresNoExistenString = string.Join(",", autoresNoExisten);
                var mensajeDeError = $"Los siguientes autores no existen: {autoresNoExistenString}";
                ModelState.AddModelError(nameof(libroCreacionDTO.AutoresId), mensajeDeError);
                return ValidationProblem();
            }


            var libro = mapper.Map<Libro>(libroCreacionDTO);
            AsignarOrdenAutores(libro);

            context.Add(libro);
            await context.SaveChangesAsync();
            var libroDTO = mapper.Map<LibroDTO>(libro);
            return CreatedAtRoute("ObtenerRegistrol", new { libro.Id }, libroDTO);

        }
        private void AsignarOrdenAutores(Libro libro)
        {
            if (libro.Autores is not null)
            {
                for (int i = 0; i < libro.Autores.Count; i++)
                {
                    libro.Autores[i].Orden = i;
                }
            }
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, LibroCreacionDTO libroCreacionDTO)
        {
            if (libroCreacionDTO.AutoresId is null || libroCreacionDTO.AutoresId.Count == 0)
            {
                ModelState.AddModelError(nameof(libroCreacionDTO.AutoresId), "No se puede crear un libro sin autores");
                return ValidationProblem();
            }

            var autoresIdExisten = await context.Autores.
                Where(x => libroCreacionDTO.AutoresId.Contains(x.Id))
                .Select(x => x.Id).ToListAsync();

            if (autoresIdExisten.Count != libroCreacionDTO.AutoresId.Count)
            {
                var autoresNoExisten = libroCreacionDTO.AutoresId.Except(autoresIdExisten);
                var autoresNoExistenString = string.Join(",", autoresNoExisten);
                var mensajeDeError = $"Los siguientes autores no existen: {autoresNoExistenString}";
                ModelState.AddModelError(nameof(libroCreacionDTO.AutoresId), mensajeDeError);
                return ValidationProblem();
            }
            var libroDB = await context.Libros.Include(x => x.Autores)
                .FirstOrDefaultAsync(x => x.Id == id);

            if(libroDB is null)
            {
                return NotFound();
            }

            libroDB = mapper.Map(libroCreacionDTO, libroDB);
            AsignarOrdenAutores(libroDB);

            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var registrosBorrados = await context.Libros.Where(x => x.Id == id).ExecuteDeleteAsync();
            if (registrosBorrados == 0)
            {
                return NotFound("Registro no entontrado");
            }
            return NoContent();
        }

    }
}
