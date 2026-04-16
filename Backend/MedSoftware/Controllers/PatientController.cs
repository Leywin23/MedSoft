using MedSoftware.Dtos.PatientDtos;
using MedSoftware.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MedSoftware.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PatientResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _patientService.GetAllAsync();
            return result.IsSuccess
                ? Ok(result.Value)
                : StatusCode(result.StatusCode, result.Error);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatient(Guid id)
        {
            var result = await _patientService.GetPatientAsync(id);
            return result.IsSuccess
                ? Ok(result.Value)
                : StatusCode(result.StatusCode, result.Error);
        }

        [HttpPost]
        [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _patientService.CreatePatientAsync(dto);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetPatient), new { id = result.Value!.Id }, result.Value)
                : StatusCode(result.StatusCode, result.Error);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdatePatient(Guid id, [FromBody] UpdatePatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _patientService.UpdatePatientAsync(id, dto);
            return result.IsSuccess
                ? Ok(result.Value)
                : StatusCode(result.StatusCode, result.Error);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeletePatient(Guid id)
        {
            var result = await _patientService.DeletePatientAsync(id);
            return result.IsSuccess
                ? NoContent()
                : StatusCode(result.StatusCode, result.Error);
        }
    }
}