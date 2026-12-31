using Microsoft.AspNetCore.Mvc;
using api_payment.Services;
using System.Threading.Tasks;

namespace api_payment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IMercadoPagoService _mercadoPagoService;

        public PaymentController(IMercadoPagoService mercadoPagoService)
        {
            _mercadoPagoService = mercadoPagoService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] string paymentData)
        {
            var result = await _mercadoPagoService.CreatePaymentAsync(paymentData);
            return Ok(result);
        }
    }
}
