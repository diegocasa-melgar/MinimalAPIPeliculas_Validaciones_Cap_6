using Dapper;
using Microsoft.Data.SqlClient;
using MinimalAPIPeliculas.Entidades;
using System.Data;

namespace MinimalAPIPeliculas.Repositorios
{
    public class RepositorioProductos : IRepositorioProductos
    {
        private readonly string? connectionString;

        public RepositorioProductos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("defaultConnection");
        }

        public async Task<List<Producto>> ObtenerTodos()
        {
            using (var conexion = new SqlConnection(connectionString))
            {

                var productos = await conexion.QueryAsync<Producto>("Productos_obtenerTodos",
                    commandType: CommandType.StoredProcedure);
                return productos.ToList();

            }

        }

        public async Task<Producto?> ObtenerPorId(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {
                //diferente al objeto de Crearproducto

                var producto = await conexion
                    .QueryFirstOrDefaultAsync<Producto>("Productos_ObtenerPorId", new { id },//pasar tipo anonimo, tiene una propiedad llamada id en la clase//diferente al objeto de Crearproducto
                    commandType: CommandType.StoredProcedure);
                return producto;
            }

        }



        public async Task<int> Crear(Producto producto)
        {
            using (var conexion = new SqlConnection(connectionString))
            {


                var id = await conexion.QuerySingleAsync<int>("Productos_Crear",
                    new
                    {
                        producto.Nombre,
                        producto.Precio,
                        producto.FechaCreacion
                    },
                    commandType: CommandType.StoredProcedure);

                producto.Id = id;
                return id;
            }


        }

        public async Task<bool> Existe(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {

                var existe = await conexion.QuerySingleAsync<bool>("Productos_ExistePorId", new { id },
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
                    .QueryAsync<int>("Productos_ObtenerVariosPorId", new { generosIds = dt },
                    commandType: CommandType.StoredProcedure);
                return idsGenerosExistentes.ToList();
            }
        }


        public async Task Actualizar(Producto producto)
        {
            using (var conexion = new SqlConnection(connectionString))
            {

                await conexion.ExecuteAsync(@"Productos_Actualizar", producto,
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task Borrar(int id)
        {
            using (var conexion = new SqlConnection(connectionString))
            {

                await conexion.ExecuteAsync("Productos_Borrar", new { id },
                    commandType: CommandType.StoredProcedure);
            }
        }
    }
}
