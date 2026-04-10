namespace MinimalAPIPeliculas.DTOs
{
    public class CrearProductoDTO
    {
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
