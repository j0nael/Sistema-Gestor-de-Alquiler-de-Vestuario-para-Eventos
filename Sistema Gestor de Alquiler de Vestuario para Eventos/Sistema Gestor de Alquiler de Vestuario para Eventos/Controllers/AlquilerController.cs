using GestorVestuario.Application.DTO;
using GestorVestuario.Infrastructure.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentValidation.AspNetCore;
using FluentValidation;

namespace GestorVestuario.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlquilerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlquilerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Alquileres
                .Include(a => a.Cliente)
                .Include(a => a.Vestuario)
                .ToListAsync();

            var list = data.Select(a => new AlquilerDto
            {
                Id = a.Id,
                ClienteId = a.ClienteId,
                VestuarioId = a.VestuarioId,
                FechaInicio = a.FechaInicio,
                FechaFin = a.FechaFin,
                Devuelto = a.Devuelto,
                Penalidad = a.Penalidad
            }).ToList();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AlquilerDto dto)
        {
            var entity = new AlquilerModel
            {
                ClienteId = dto.ClienteId,
                VestuarioId = dto.VestuarioId,
                FechaInicio = dto.FechaFin,
                FechaFin = dto.FechaFin,
                Devuelto = false,
                Penalidad = 0
            };

            _context.Alquileres.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(dto);
        }

        [HttpPut]
        public async Task<IActionResult> Update(AlquilerDto dto)
        {
            var entity = await _context.Alquileres.FindAsync(dto.Id);
            if (entity == null)
                return NotFound("Alquiler no encontrado");
            entity.ClienteId = dto.ClienteId;
            entity.VestuarioId = dto.VestuarioId;
            entity.FechaInicio = dto.FechaInicio;
            entity.FechaFin = dto.FechaFin;
            entity.Devuelto = dto.Devuelto;
            entity.Penalidad = dto.Penalidad;
            await _context.SaveChangesAsync();
            return Ok(dto);

        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Alquileres.FindAsync(id);
            if (entity == null)
                return NotFound("Alquiler no encontrado");
            _context.Alquileres.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok("Alquiler eliminado");
        }

    }
    }