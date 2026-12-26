using ClinicManagementSystem.DTOs.Doctor;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class DoctorsController(IDoctorService doctorService): ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
           var result = await doctorService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id , CancellationToken ct)
        {
            var result = await doctorService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var result = await doctorService.CreateAsync(dto, ct);
            if (result.Id == 0) return Conflict();
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType (StatusCodes.Status204NoContent)]
        [ProducesResponseType (StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            var result = await doctorService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType (StatusCodes.Status204NoContent)]
        [ProducesResponseType (StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id,CancellationToken ct)
        {
            var result = await doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    
    }
}
