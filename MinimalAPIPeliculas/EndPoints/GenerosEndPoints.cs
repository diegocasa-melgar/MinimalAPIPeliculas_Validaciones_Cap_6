using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using MinimalAPIPeliculas.DTOs;
using MinimalAPIPeliculas.Entidades;
using MinimalAPIPeliculas.Filtros;
using MinimalAPIPeliculas.Repositorios;

namespace MinimalAPIPeliculas.EndPoints
{
    public static class GenerosEndPoints
    {
        public static RouteGroupBuilder MapGeneros(this RouteGroupBuilder group)
        {
            group.MapGet("/", ObtenerGeneros).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("generos-get"));

            //group.MapGet("/{id:int}", ObtenerGeneneroPorId);
            //group.MapGet("/{id:int}", ObtenerGeneneroPorId).AddEndpointFilter<FiltroDePrueba>();
            group.MapGet("/{id:int}", ObtenerGeneneroPorId);
            //group.MapPost("/", CrearGenero);
            //group.MapPost("/", CrearGenero).AddEndpointFilter<FiltroValidacionesGeneros>();
            group.MapPost("/", CrearGenero).AddEndpointFilter<FiltroValidaciones<CrearGeneroDTO>>();
            //group.MapPut("/{id:int}", ActualizarGenero).AddEndpointFilter<FiltroValidacionesGeneros>(); 
            group.MapPut("/{id:int}", ActualizarGenero).AddEndpointFilter<FiltroValidaciones<CrearGeneroDTO>>();
            group.MapDelete("/{id:int}", BorrarGenero);

            return group;
        }

        //static async Task<Ok<List<Genero>>> ObtenerGeneros(IRepositorioGeneros repositorio)
        //{
        //    var generos = await repositorio.ObtenerTodos();
        //    return TypedResults.Ok(generos);
        //}

        ////capitulo56
        //static async Task<Ok<List<GeneroDTO>>> ObtenerGeneros(IRepositorioGeneros repositorio)
        //{
        //    var generos = await repositorio.ObtenerTodos();
        //    var generosDTO=generos.Select(x => new GeneroDTO { Id=x.Id,Nombre=x.Nombre}).ToList();
        //    return TypedResults.Ok(generosDTO);
        //}

        //capitulo58 mapper
        static async Task<Ok<List<GeneroDTO>>> ObtenerGeneros(IRepositorioGeneros repositorio,
            IMapper mapper)
        {
            var generos = await repositorio.ObtenerTodos();
            var generosDTO = mapper.Map<List<GeneroDTO>>(generos);
            return TypedResults.Ok(generosDTO);
        }




        //////capitulo56
        //static async Task<Results<Ok<GeneroDTO>, NotFound>> ObtenerGeneneroPorId(int id,
        //    IRepositorioGeneros repositorio)
        //{
        //    var genero = await repositorio.ObtenerPorId(id);

        //    if (genero is null)
        //    {
        //        return TypedResults.NotFound();
        //    }

        //    var generoDTO = new GeneroDTO
        //    {
        //        Id = id,
        //        Nombre = genero.Nombre,
        //    };


        //    return TypedResults.Ok(generoDTO);

        //}

        ////capitulo58 mappers
        static async Task<Results<Ok<GeneroDTO>, NotFound>> ObtenerGeneneroPorId(int id,
            IRepositorioGeneros repositorio,
           IMapper mapper )
        {
            var genero = await repositorio.ObtenerPorId(id);

            if (genero is null)
            {
                return TypedResults.NotFound();
            }

            var generoDTO = mapper.Map<GeneroDTO>(genero);

            return TypedResults.Ok(generoDTO);

        }

        ////ver cap 55
        // //crear genero
        //static async Task<Created<Genero>> CrearGenero(Genero genero, IRepositorioGeneros repositorio,
        //    IOutputCacheStore outputCacheStore)
        //{
        //    var id = await repositorio.Crear(genero);
        //    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea d einmediato
        //    return TypedResults.Created($"/generos/{id}", genero);
        //}

        //ver cap 57
        //crear genero
        //static async Task<Created<GeneroDTO>> CrearGenero(CrearGeneroDTO crearGeneroDTO,
        //    IRepositorioGeneros repositorio,
        //    IOutputCacheStore outputCacheStore)
        //{

        //    var genero = new Genero
        //    {
        //        Nombre=crearGeneroDTO.Nombre
        //    };
        //    var id = await repositorio.Crear(genero);
        //    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea d einmediato

        //    var generoDTO = new GeneroDTO
        //    {
        //        Id = id,
        //        Nombre = genero.Nombre,
        //    };

        //    return TypedResults.Created($"/generos/{id}", generoDTO);
        //}

        //capitulo 58 autommaper

        //static async Task<Results<Created<GeneroDTO>,ValidationProblem>> 
        //    CrearGenero(CrearGeneroDTO crearGeneroDTO,
        //    IRepositorioGeneros repositorio,
        //    IOutputCacheStore outputCacheStore,
        //    IMapper mapper,
        //    IValidator<CrearGeneroDTO> validador)

        //codigo con validadores capitulo 107

        static async Task<Results<Created<GeneroDTO>, ValidationProblem>>
        CrearGenero(CrearGeneroDTO crearGeneroDTO,
        IRepositorioGeneros repositorio,
        IOutputCacheStore outputCacheStore,
        IMapper mapper)

        {
           

            //mapper
            var genero = mapper.Map<Genero>(crearGeneroDTO);

            var id = await repositorio.Crear(genero);
            await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea d einmediato

            var generoDTO=mapper.Map<GeneroDTO>(genero);
       

            return TypedResults.Created($"/generos/{id}", generoDTO);
        }




        /////actualizar
        //static async Task<Results<NoContent, NotFound>> ActualizarGenero(int id, Genero genero,
        //                                    IRepositorioGeneros repositorio,
        //                                    IOutputCacheStore outputCacheStore)
        //{
        //    var existe = await repositorio.Existe(id);

        //    if (!existe)
        //    {
        //        return TypedResults.NotFound();
        //    }

        //    await repositorio.Actualizar(genero);
        //    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
        //    return TypedResults.NoContent();
        //}

        ////despues de hacer DTOs
        ////capitulo 56 
        //static async Task<Results<NoContent, NotFound>> ActualizarGenero(int id,
        //                                    CrearGeneroDTO crearGeneroDTO,
        //                                    IRepositorioGeneros repositorio,
        //                                    IOutputCacheStore outputCacheStore)
        //{
        //    var existe = await repositorio.Existe(id);

        //    if (!existe)
        //    {
        //        return TypedResults.NotFound();
        //    }

        //    var genero = new Genero
        //    {
        //        Id = id,
        //        Nombre = crearGeneroDTO.Nombre
        //    };

        //    await repositorio.Actualizar(genero);
        //    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
        //    return TypedResults.NoContent();
        //}

        //automappers
        //static async Task<Results<NoContent, NotFound,ValidationProblem>> ActualizarGenero(int id,
        //                                    CrearGeneroDTO crearGeneroDTO,
        //                                    IRepositorioGeneros repositorio,
        //                                    IOutputCacheStore outputCacheStore,
        //                                    IMapper mapper,
        //                                    IValidator<CrearGeneroDTO> validador)

        static async Task<Results<NoContent, NotFound, ValidationProblem>> ActualizarGenero(int id,
                                     CrearGeneroDTO crearGeneroDTO,
                                     IRepositorioGeneros repositorio,
                                     IOutputCacheStore outputCacheStore,
                                     IMapper mapper)
        {

            
            var existe = await repositorio.Existe(id);

            if (!existe)
            {
                return TypedResults.NotFound();
            }

            var genero = mapper.Map<Genero>(crearGeneroDTO);
            genero.Id = id;

            await repositorio.Actualizar(genero);
            await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
            return TypedResults.NoContent();
        }

        static async Task<Results<NoContent, NotFound>> BorrarGenero(int id, IRepositorioGeneros repositorio,
           IOutputCacheStore outputCacheStore)
        {
            var existe = await repositorio.Existe(id);

            if (!existe)
            {
                return TypedResults.NotFound();
            }

            await repositorio.Borrar(id);
            await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
            return TypedResults.NoContent();
        }
    }
}
