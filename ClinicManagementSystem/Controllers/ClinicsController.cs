using ClinicManagementSystem.DTOs.Clinic;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        {
            var result = await clinicService.GetAllClinicsAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var result = await clinicService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto,CancellationToken ct)
        {
            var result = await clinicService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut ("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Update(int id,UpdateClinicDto dto, CancellationToken ct)
        {
            var result = await clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch ("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ChangeStatus(int id,UpdateClinicStatusDto dto, CancellationToken ct)
        {
            var result = await clinicService.ChangeStatusAsync(id,dto,ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete ("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await clinicService.DeleteAsync(id,ct);
            return result ? NoContent() : NotFound();
        }
    }
}
