using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehiculosAPI.Data;
using VehiculosAPI.DTOs;
using VehiculosAPI.Models;

namespace VehiculosAPI.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class VehiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiculosController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/v1/vehiculos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var vehiculos = await _context.Vehiculos.ToListAsync();
            return Ok(vehiculos);
        }

        // GET api/v1/vehiculos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null) return NotFound();
            return Ok(vehiculo);
        }

        // POST api/v1/vehiculos
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VehiculoDto dto)
        {
            var vehiculo = new Vehiculo
            {
                Placa  = dto.Placa,
                Marca  = dto.Marca,
                Modelo = dto.Modelo,
                Activo = dto.Activo
            };

            _context.Vehiculos.Add(vehiculo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = vehiculo.Id }, vehiculo);
        }

        // PUT api/v1/vehiculos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] VehiculoDto dto)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null) return NotFound();

            vehiculo.Placa  = dto.Placa;
            vehiculo.Marca  = dto.Marca;
            vehiculo.Modelo = dto.Modelo;
            vehiculo.Activo = dto.Activo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/v1/vehiculos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null) return NotFound();

            _context.Vehiculos.Remove(vehiculo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}