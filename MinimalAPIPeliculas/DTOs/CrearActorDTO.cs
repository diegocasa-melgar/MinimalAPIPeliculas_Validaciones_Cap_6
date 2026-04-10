namespace MinimalAPIPeliculas.DTOs
{
    public class CrearActorDTO
    {
        public string Nombre { get; set; } = null;
        public DateTime FechaNacimiento { get; set; }
        public IFormFile? Foto { get; set; }//archivo tipo de dato pdf,doc, etc, porque lo vamos a crear de cero
        //puede que no le envie una foto
    }
}
