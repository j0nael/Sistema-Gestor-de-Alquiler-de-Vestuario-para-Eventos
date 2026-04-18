using FluentValidation;
using GestorVestuario.Infrastructure.Model;

namespace GestorVestuario.Application.Validation
{
    public class ValidationCategoria : AbstractValidator<CategoriaModel>
    {
        private readonly AppDbContext _context;

        public ValidationCategoria(AppDbContext context)
        {
            _context = context;

            RuleFor(c => c.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100);

            RuleFor(c => c.Nombre)
                .MustAsync(async (nombre, cancel) =>
                {
                    return !_context.Categorias.Any(x => x.Nombre == nombre);
                })
                .WithMessage("La categoría ya existe.");
        }
    }
}