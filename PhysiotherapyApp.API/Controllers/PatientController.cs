using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhysiotherapyApp.Application.DTOs;
using PhysiotherapyApp.Application.Interfaces.Services;

namespace PhysiotherapyApp.API.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class PatientController : ControllerBase 
    {
        private readonly IClientService _service;

        public PatientController(
            IClientService service)
        {
            _service = service;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var pacientes = await _service.ObtenerTodosAsync();

            return Ok(pacientes);
        }

        // GET: api/pacientes/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var client = await _service.ObtenerPorIdAsync(id);

            if (client is null)
                return NotFound();

            return Ok(client);
        }

        // POST: api/pacientes
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] ClientCrearDto dto)
        {
            try
            {
                var paciente = await _service.CrearAsync(dto);

                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = paciente.Id },
                    paciente);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        // PUT: api/pacientes/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ClientActualizarDto dto)
        {
            try
            {
                var actualizado = await _service
                    .ActualizarAsync(id, dto);

                if (!actualizado)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        // DELETE: api/pacientes/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return NoContent();
        }
    }
}