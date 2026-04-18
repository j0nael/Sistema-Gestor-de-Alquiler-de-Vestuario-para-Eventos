using FluentValidation;
using GestorVestuario.Infrastructure.Model;
using GestorVestuario.Infrastructure;

namespace GestorVestuario.Application.Validation
{
    public class ValidationAlquiler : AbstractValidator<AlquilerModel>
    {
        private readonly AppDbContext _context;

        public ValidationAlquiler(AppDbContext context)
        {
            _context = context;

            RuleFor(a => a.ClienteId)
                .MustAsync(async (id, cancel) =>
                {
                    return _context.Clientes.Any(c => c.Id == id);
                })
                .WithMessage("El cliente no existe.");

            RuleFor(a => a.VestuarioId)
                .MustAsync(async (id, cancel) =>
                {
                    return _context.Vestuarios.Any(v => v.Id == id);
                })
                .WithMessage("El vestuario no existe.");

            RuleFor(a => a.FechaFin)
                .GreaterThan(DateTime.Now)
                .WithMessage("La fecha debe ser futura.");
        }
    }
}