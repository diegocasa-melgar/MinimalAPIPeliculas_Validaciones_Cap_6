using Dapper;
using Microsoft.Data.SqlClient;
using MinimalAPIPeliculas.Entidades;
using System.Data;

namespace MinimalAPIPeliculas.Repositorios
{
    public class RepositorioGeneros : IRepositorioGeneros
    {
        private readonly string? connectionString;//campo de solo lectura

        public RepositorioGeneros(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("defaultConnection");
        }


        public async Task<List<Genero>> ObtenerTodos()
        {
            using (var conexion = new SqlConnection(connectionString))
            {

                //sentencia sql directo
                //var generos = await conexion.QueryAsync<Genero>(@"
                //                                                select Id,Nombre
                //                                                from Generos
                //                                                order by Nombre");

                var generos = await conexion.QueryAsync<Genero>("Generos_obtenerTodos",
                    commandType:CommandType.StoredProcedure);
                return generos.ToList();
                    
            }

        }

        public async Task<Genero?> ObtenerPorId(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                ////sql directo
                //var genero = await conexion.QueryFirstOrDefaultAsync<Genero>(
                //                            @"select Id,Nombre
                //                            from Generos
                //                            where Id=@Id", new {id=id}); //pasar tipo anonimo, tiene una propiedad llamada id en la clase
                //                                                         //diferente al objeto de CrearGenero

                var genero = await conexion
                    .QueryFirstOrDefaultAsync<Genero>("Generos_ObtenerPorId", new {id},//pasar tipo anonimo, tiene una propiedad llamada id en la clase//diferente al objeto de CrearGenero
                    commandType: CommandType.StoredProcedure); 
                return genero;
            }

        }



        public async Task<int> Crear(Genero genero)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                //var query = conexion.Query("SELECT 1").FirstOrDefault();
                //var id = await conexion.QuerySingleAsync<int>(@"
                //          INSERT INTO Generos (Nombre)
                //          VALUES (@Nombre);

                //          select SCOPE_IDENTITY();
                //            ",genero);

                var id = await conexion.QuerySingleAsync<int>("Generos_Crear", 
                    new {genero.Nombre},
                    commandType:CommandType.StoredProcedure);

                genero.Id = id;
                return id;
            }

           // return Task.FromResult(0);
        }

        public async Task<bool> Existe(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                //var existe = await conexion.QuerySingleAsync<bool>(@"
                //                                        IF EXISTS(SELECT 1 FROM Generos WHERE Id=@Id)
                //                                        SELECT 1
                //                                        ELSE
                //                                        SELECT 0
                //                                        ",new {id});

                var existe = await conexion.QuerySingleAsync<bool>("Generos_ExistePorId", new { id },
                                commandType: CommandType.StoredProcedure);
                return existe;
            }
        }

        //sobre carga y se crea meotodo para el validador si existe el mismo Nombre en la base de datos   public async Task<bool> Existe(int id, string nombre)
        public async Task<bool> Existe(int id, string nombre)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                var existe = await conexion
                    .QuerySingleAsync<bool>("Generos_ExistePorIdYNombre",
                    new { id, nombre },
                    commandType: CommandType.StoredProcedure);
                return existe;
            }
        }

        public async Task<List<int>> Existen(List<int> ids)//lo mismo del sp [Generos_ObtenerVariosPorId]
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));

            foreach (var id in ids)
            {
                dt.Rows.Add(id);
            }

            using (var conexion = new SqlConnection(connectionString))
            {
                var idsGenerosExistentes = await conexion
                    .QueryAsync<int>("Generos_ObtenerVariosPorId", new { generosIds = dt },
                    commandType: CommandType.StoredProcedure);
                return idsGenerosExistentes.ToList();
            }
        }

        public async Task Actualizar(Genero genero)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                //ExecuteAsync no necesita que retorne algo
                //await conexion.ExecuteAsync(@"
                //                            update g
                //                            set Nombre=@Nombre
                //                            from Generos g
                //                            where Id=@Id", genero);

                await conexion.ExecuteAsync(@"Generos_Actualizar", genero,
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task Borrar(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                //ExecuteAsync no necesita que retorne algo
                //await conexion.ExecuteAsync(@"DELETE Generos
                //                            where Id=@Id", new { id });

                await conexion.ExecuteAsync("Generos_Borrar", new { id },
                    commandType: CommandType.StoredProcedure);
            }
        }
    }
}
