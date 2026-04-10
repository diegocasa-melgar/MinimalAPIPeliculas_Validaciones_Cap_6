using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using MinimalAPIPeliculas.DTOs;
using MinimalAPIPeliculas.Entidades;
using MinimalAPIPeliculas.Repositorios;

namespace MinimalAPIPeliculas.EndPoints
{
    public static class ProductosEndPoints
    {
        public static RouteGroupBuilder MapProductos(this RouteGroupBuilder group)
        {
            group.MapGet("/", ObtenerProductos).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("productos-get"));

            group.MapGet("/{id:int}", ObtenerProductoPorId);
            group.MapPost("/", CrearProducto);
            group.MapPut("/{id:int}", ActualizarProducto);
            group.MapDelete("/{id:int}", BorrarProducto);

            return group;
        }


        //capitulo58 mapper
        static async Task<Ok<List<ProductoDTO>>> ObtenerProductos(IRepositorioProductos repositorio,
            IMapper mapper)
        {
            var productos = await repositorio.ObtenerTodos();
            var productosDTO = mapper.Map<List<ProductoDTO>>(productos);
            return TypedResults.Ok(productosDTO);
        }


        ////capitulo58 mappers
        static async Task<Results<Ok<ObtenerProductoPorIdDTO>, NotFound>> ObtenerProductoPorId(int id,
            IRepositorioProductos repositorio,
           IMapper mapper)
        {
            var producto = await repositorio.ObtenerPorId(id);

            if (producto is null)
            {
                return TypedResults.NotFound();
            }

            var ProductoDTO = mapper.Map<ObtenerProductoPorIdDTO>(producto);

            return TypedResults.Ok(ProductoDTO);

        }



        static async Task<Created<ProductoDTO>> CrearProducto(CrearProductoDTO crearProductoDTO,
    IRepositorioProductos repositorio,
    IOutputCacheStore outputCacheStore,
    IMapper mapper)
        {
            //mapper
            var producto = mapper.Map<Producto>(crearProductoDTO);

            var id = await repositorio.Crear(producto);
            await outputCacheStore.EvictByTagAsync("productos-get", default);//limoiando cache para que al hacer insert se vea d einmediato

            var productoDTO = mapper.Map<ProductoDTO>(producto);


            return TypedResults.Created($"/productos/{id}", productoDTO);
        }






        //automappers
        static async Task<Results<NoContent, NotFound>> ActualizarProducto(int id,
                                            CrearProductoDTO crearProductoDTO,
                                            IRepositorioProductos repositorio,
                                            IOutputCacheStore outputCacheStore,
                                            IMapper mapper)
        {
            var existe = await repositorio.Existe(id);

            if (!existe)
            {
                return TypedResults.NotFound();
            }

            var producto = mapper.Map<Producto>(crearProductoDTO);
            producto.Id = id;

            await repositorio.Actualizar(producto);
            await outputCacheStore.EvictByTagAsync("productos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
            return TypedResults.NoContent();
        }

        static async Task<Results<NoContent, NotFound>> BorrarProducto(int id, IRepositorioProductos repositorio,
           IOutputCacheStore outputCacheStore)
        {
            var existe = await repositorio.Existe(id);

            if (!existe)
            {
                return TypedResults.NotFound();
            }

            await repositorio.Borrar(id);
            await outputCacheStore.EvictByTagAsync("productos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
            return TypedResults.NoContent();
        }
    }
}
