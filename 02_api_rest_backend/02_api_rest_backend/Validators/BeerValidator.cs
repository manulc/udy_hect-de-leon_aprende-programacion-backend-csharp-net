using _02_api_rest_backend.DTOs;
using FluentValidation;

namespace _02_api_rest_backend.Validators
{
    // Validador sobre los campos del DTO BeerRequestDTO.
    public class BeerValidator : AbstractValidator<BeerRequestDTO>
    {
        public BeerValidator()
        {
            // Valida que no sea null y que no esté vacío.
            // Con el método "WithMessage" podemos sobrescribir el mensaje de error de validación por defecto por uno nuestro personalizado.
            RuleFor(beer => beer.Name).NotEmpty().WithMessage("El nombre tiene que ser obligatorio");
            // Valida que la longitud del nombre esté entre 2 y 20 caracteres.
            RuleFor(beer => beer.Name).Length(2, 20).WithMessage("El nombre debe tener entre 2 y 20 caracteres");
            // Valida que el id de la marca de la cerveza no sea nulo.
            RuleFor(beer => beer.BrandId).NotNull().WithMessage("El id de la marca es obligatorio");
            // Valida que el id de la marca de la cerveza sea un número positivo.
            RuleFor(beer => beer.BrandId).GreaterThan(0).WithMessage("El id de la marca debe ser un número positivo");
            // Valida que la tasa de alcohol de la cerveza sea un número positivo.
            // {PropertyName} -> Obtiene el nombre de la propiedad indicada.
            RuleFor(beer => beer.Alcohol).GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a 0");
        }
    }
}
