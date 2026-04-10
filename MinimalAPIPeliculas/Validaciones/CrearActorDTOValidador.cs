using FluentValidation;
using MinimalAPIPeliculas.DTOs;

namespace MinimalAPIPeliculas.Validaciones
{
    public class CrearActorDTOValidador:AbstractValidator<CrearActorDTO>
    {
        public CrearActorDTOValidador()
        {
            //RuleFor(x => x.Nombre).NotEmpty().WithMessage("EL Campo {PropertyName} es RequeridoMensaje")
              RuleFor(x => x.Nombre).NotEmpty().WithMessage(Utilidades.CampoRequeridoMensaje)
                 .MaximumLength(150).WithMessage(Utilidades.MaximumLengthMensaje);
            //.MaximumLength(150).WithMessage("EL Campo {PropertyName} debe tener menos de {MaxLength} caracteres");
                       

            var fechaMinima = new DateTime(1900, 1, 1);

            RuleFor(x => x.FechaNacimiento).GreaterThanOrEqualTo(fechaMinima)
                .WithMessage(Utilidades.GreaterThanOrEqualToMensaje(fechaMinima));
            //.WithMessage("EL Campo {PropertyName} debe ser posterior a " + fechaMinima.ToString("yyyy-MM-dd"));
        }
    }
}
