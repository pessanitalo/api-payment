using System.Threading.Tasks;
using System.Net.Http;

namespace api_payment.Services
{
    public interface IMercadoPagoService
    {
        Task<string> CreatePaymentAsync(string paymentData);
    }
}
