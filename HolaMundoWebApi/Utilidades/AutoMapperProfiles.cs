using AutoMapper;
using BibliotecaApi.DTOs;
using BibliotecaApi.Entidades;

namespace BibliotecaApi.Utilidades
{
    public class AutoMapperProfiles:Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Autor, AutorDTO>()
                .ForMember(dto => dto.NombreCompleto, cofig => cofig.MapFrom(autor
                => MapearNombreYApellidoAutor(autor)));

            CreateMap<Autor, AutorConLibrosDTO>()
                .ForMember(dto => dto.NombreCompleto, cofig => cofig.MapFrom(autor
                => MapearNombreYApellidoAutor(autor)));

            CreateMap<AutorCreacionDTO, Autor>();
            CreateMap<Autor, AutorPatchDTO>().ReverseMap();

            CreateMap<AutorLibro, LibroDTO>()
                .ForMember(dto => dto.Id, cf => cf.MapFrom(ent => ent.LibroId))
                .ForMember(dto => dto.Titulo, cf => cf.MapFrom(ent => ent.Libro!.Titulo));



            CreateMap<Libro, LibroDTO>();
            CreateMap<LibroCreacionDTO, Libro>().ForMember(ent => ent.Autores,
                config => config.MapFrom(dto => dto.AutoresId.Select
                (id => new AutorLibro { AutorId = id })));


            CreateMap<Libro, LibroConAutorDTO>();

            CreateMap<AutorLibro, AutorDTO>()
            .ForMember(dto => dto.Id, config => config.MapFrom(ent => ent.AutorId))
            .ForMember(dto => dto.NombreCompleto,
             config => config.MapFrom(ent => MapearNombreYApellidoAutor(ent.Autor!)));

            CreateMap<LibroCreacionDTO, AutorLibro>()
            .ForMember(ent => ent.Libro, config => config.MapFrom(dto => new Libro { Titulo = dto.Titulo }));




            CreateMap<CometarioCreacionDTO, Comentario>();
            CreateMap<Comentario, ComentarioDTO>()
                .ForMember(dto => dto.UsuarioEmail, cf => cf.MapFrom(ent => ent.Usuario!.Email));
            CreateMap<ComentarioPatchDTO, Comentario>().ReverseMap();


            CreateMap<Usuario, UsuarioDTO>();



        }
        private string MapearNombreYApellidoAutor(Autor autor) => $"{autor.Nombres} {autor.Apellidos}";
    }
}
