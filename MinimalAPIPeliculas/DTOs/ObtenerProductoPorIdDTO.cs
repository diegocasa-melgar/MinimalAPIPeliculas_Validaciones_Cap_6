namespace MinimalAPIPeliculas.DTOs
{
    public class ObtenerProductoPorIdDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
    }
}
