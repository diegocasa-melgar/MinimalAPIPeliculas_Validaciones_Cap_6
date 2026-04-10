using MinimalAPIPeliculas.Entidades;

namespace MinimalAPIPeliculas.Repositorios
{
    public interface IRepositorioProductos
    {
        Task Actualizar(Producto producto);
        Task Borrar(int id);
        Task<int> Crear(Producto producto);
        Task<bool> Existe(int id);
        Task<List<int>> Existen(List<int> ids);
        Task<Producto?> ObtenerPorId(int id);
        Task<List<Producto>> ObtenerTodos();
    }
}