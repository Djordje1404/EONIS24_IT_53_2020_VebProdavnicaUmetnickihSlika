using Stripe;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public static class StripeUtility
    {
        public static async Task<Event> ConstructEvent(HttpRequest request, string webhookSecret)
        {
            string json;
            using (var reader = new StreamReader(request.Body))
            {
                json = await reader.ReadToEndAsync();
            }

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json, request.Headers["Stripe-Signature"], webhookSecret);
                return stripeEvent;
            }
            catch (StripeException)
            {
                return null;
            }
        }
    }
}
