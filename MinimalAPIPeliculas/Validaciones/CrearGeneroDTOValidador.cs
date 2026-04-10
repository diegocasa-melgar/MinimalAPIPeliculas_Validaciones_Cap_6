using FluentValidation;
using MinimalAPIPeliculas.DTOs;
using MinimalAPIPeliculas.Repositorios;

namespace MinimalAPIPeliculas.Validaciones
{
    public class CrearGeneroDTOValidador : AbstractValidator<CrearGeneroDTO>
    {
        public CrearGeneroDTOValidador(IRepositorioGeneros repositorioGeneros,IHttpContextAccessor httpContextAccessor)
        {
            var valorDeRutaId = httpContextAccessor.HttpContext?.Request.RouteValues["id"];
            var id = 0;

            if(valorDeRutaId is string valorString)
            {
                int.TryParse(valorString, out id );
            }


            //RuleFor(x=>x.Nombre).NotEmpty().WithMessage("El campo {PropertyName} es requerido").
                RuleFor(x => x.Nombre).NotEmpty().WithMessage(Utilidades.CampoRequeridoMensaje).
                MaximumLength(30).WithMessage(Utilidades.MaximumLengthMensaje).
                //MaximumLength(30).WithMessage("El campo {PropertyName} debe tener menos de {MaxLength} caracteres").
                Must(Utilidades.PrimeraLetraEnMayusculas).WithMessage(Utilidades.PrimeraLetraMayusculaMensaje).
                MustAsync(async(nombre,_)=>
                {
                    var existe = await repositorioGeneros.Existe(id: id, nombre);
                    return !existe;
                }).WithMessage(g=>$"Ya Existe un genero con el nombre {g.Nombre}");
        }


    }
}
