namespace MinimalAPIPeliculas.DTOs
{
    //le lectura
    public class ActorDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null;
        public DateTime FechaNacimiento { get; set; }
        public string? Foto { get; set; }//aqui se usa string porque es de lectura
    }
}
