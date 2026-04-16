using MedSoftware.Dtos.PaymentDtos;
using MedSoftware.IRepositories;
using MedSoftware.IServices;
using MedSoftware.Mappers;
using MedSoftware.Projections.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MedSoftware.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentRepository _paymentRepository;
        private readonly PatientPaymentsProjectionStore _projectionStore;

        public PaymentController(
            IPaymentService paymentService,
            IPaymentRepository paymentRepository,
            PatientPaymentsProjectionStore projectionStore)
        {
            _paymentService = paymentService;
            _paymentRepository = paymentRepository;
            _projectionStore = projectionStore;
        }

        [HttpPost("process")]
        [ProducesResponseType(typeof(PaymentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _paymentService.ProcessPaymentAsync(
                request.AppointmentId,
                request.Method,
                request.ToPaymentRequest());

            return result.IsSuccess
                ? Ok(result.Value)
                : StatusCode(result.StatusCode, result.Error);
        }

        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(IEnumerable<Models.Payment>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPatientPayments(Guid patientId)
        {
            var payments = await _paymentRepository.GetByPatientIdAsync(patientId);
            return Ok(payments);
        }

        [HttpGet("appointment/{appointmentId}")]
        [ProducesResponseType(typeof(IEnumerable<Models.Payment>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAppointmentPayments(Guid appointmentId)
        {
            var payments = await _paymentRepository.GetByAppointmentIdAsync(appointmentId);
            return Ok(payments);
        }

        [HttpGet("projection/patient/{patientId}")]
        [ProducesResponseType(typeof(PatientPaymentsProjection), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPatientPaymentsProjection(Guid patientId)
        {
            var projection = _projectionStore.GetByPatientId(patientId);
            return projection is null
                ? NotFound($"No payment projection found for patient {patientId}.")
                : Ok(projection);
        }
    }
}