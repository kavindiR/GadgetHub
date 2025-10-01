using GadgetHub.Api.Models;

namespace GadgetHub.Api.Interfaces
{
    public interface IEmailService
    {
        Task SendOrderConfirmationAsync(Order order);
        Task SendQuotationReceivedAsync(Order order, List<Quotation> quotations);
        Task SendOrderPlacedAsync(Order order, Quotation selectedQuotation);
        Task SendOrderCompletedAsync(Order order);
        Task SendOrderUpdateAsync(Order order, string message);
    }
}
