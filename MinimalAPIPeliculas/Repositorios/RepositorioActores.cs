using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using MinimalAPIPeliculas.DTOs;
using MinimalAPIPeliculas.Entidades;
using System.Data;
using System.Net.Http;

namespace MinimalAPIPeliculas.Repositorios
{
    public class RepositorioActores : IRepositorioActores
    {
        private readonly string connectionString;
        private readonly HttpContext httpContext;

        //constructor (ctor)
        //public RepositorioActores(IConfiguration configuration)
        public RepositorioActores(IConfiguration configuration,
           IHttpContextAccessor httpContextAccessor)
        {
            connectionString = configuration.GetConnectionString("defaultConnection")!;
            httpContext = httpContextAccessor.HttpContext!;
        }
        //public async Task<List<Actor>> ObtenerTodos()
        //{
        //    using (var conexion = new SqlConnection(connectionString))
        //    {

        //        var actores = await conexion.QueryAsync<Actor>("Actores_ObtenerTodos",
        //        commandType: CommandType.StoredProcedure);
        //        return actores.ToList();

        //    }

        //}

        public async Task<List<Actor>> ObtenerTodos(PaginacionDTO paginacionDTO)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                var actores = await conexion.QueryAsync<Actor>("Actores_ObtenerTodos",
                    new { paginacionDTO.Pagina, paginacionDTO.RecordsPorPagina },
                    commandType: CommandType.StoredProcedure);

                //cantdad de actores
                var cantidadActores = await conexion.QuerySingleAsync<int>(
                "Actores_Cantidad", commandType: CommandType.StoredProcedure);

                //cantidade depaginacion 
                httpContext.Response.Headers.Append("cantidadTotalRegistros",
                    cantidadActores.ToString());

                return actores.ToList();
            }
        }


        public async Task<Actor?> ObtenerPorId(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                var actor = await conexion
                    .QueryFirstOrDefaultAsync<Actor>("Actores_ObtenerPorId", new { id },
                    commandType: CommandType.StoredProcedure);
                return actor;
            }

        }

        public async Task<List<Actor>> ObtenerPorNombre(string nombre)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                var actores = await conexion.QueryAsync<Actor>("Actores_ObtenerPorNombre",
                    new { nombre }, commandType: CommandType.StoredProcedure);
                return actores.ToList();
            }
        }

        public async Task<int> Crear(Actor actor)
        {
            using (var conexion = new SqlConnection(connectionString))
            {

                var id = await conexion.QuerySingleAsync<int>("Actores_Crear",
                    new
                    {
                        actor.Nombre,
                        actor.FechaNacimiento,
                        actor.Foto
                    },
                    commandType: CommandType.StoredProcedure);

                actor.Id = id;
                return id;
            }


        }

        public async Task Actualizar(Actor actor)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                await conexion.ExecuteAsync(@"Actores_Actualizar", actor,
                commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<bool> Existe(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                var existe = await conexion.QuerySingleAsync<bool>("Actores_ExistePorId", new { id },
                                commandType: CommandType.StoredProcedure);
                return existe;
            }
        }

        public async Task<List<int>> Existen(List<int> ids)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));

            foreach (var id in ids)
            {
                dt.Rows.Add(id);
            }

            using (var conexion = new SqlConnection(connectionString))
            {
                var idsGenerosExistentes = await conexion.QueryAsync<int>
                    ("Actores_ObtenerVariosPorId", new { actoresIds = dt },
                    commandType: CommandType.StoredProcedure);

                return idsGenerosExistentes.ToList();
            }
        }

        public async Task Borrar(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                await conexion.ExecuteAsync("Actores_Borrar", new { id },
                commandType: CommandType.StoredProcedure);
            }
        }
    }
}
