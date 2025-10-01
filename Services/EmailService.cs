using System.Net;
using System.Net.Mail;
using System.Text;
using GadgetHub.Api.Interfaces;
using GadgetHub.Api.Models;
using Microsoft.Extensions.Configuration;

namespace GadgetHub.Api.Services
{
    public class EmailService : IEmailService, IDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly SmtpClient _smtpClient;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            
            // Configure SMTP client
            _smtpClient = new SmtpClient
            {
                Host = _configuration["Email:SmtpHost"] ?? "smtp.gmail.com",
                Port = int.Parse(_configuration["Email:SmtpPort"] ?? "587"),
                EnableSsl = bool.Parse(_configuration["Email:EnableSsl"] ?? "true"),
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    _configuration["Email:Username"],
                    _configuration["Email:Password"]
                )
            };
            
            _logger.LogInformation("EmailService initialized with SMTP Host: {Host}, Port: {Port}", 
                _smtpClient.Host, _smtpClient.Port);
        }

        public async Task SendOrderConfirmationAsync(Order order)
        {
            try
            {
                var subject = $"Order Confirmation - GadgetHub Order #{order.OrderId}";
                var body = GenerateOrderConfirmationHtml(order);
                
                await SendEmailAsync(order.CustomerEmail, order.CustomerName, subject, body);
                
                _logger.LogInformation("Order confirmation email sent to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order confirmation email to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
        }

        public Task SendQuotationReceivedAsync(Order order, List<Quotation> quotations)
        {
            // Skip sending quotation details to customers - this is internal business process
            _logger.LogInformation("Quotations received for Order #{OrderId} - skipping customer notification (internal process)", order.OrderId);
            return Task.CompletedTask;
        }

        public async Task SendOrderPlacedAsync(Order order, Quotation selectedQuotation)
        {
            try
            {
                var subject = $"Order Placed Successfully - GadgetHub Order #{order.OrderId}";
                var body = GenerateOrderPlacedHtml(order, selectedQuotation);
                
                await SendEmailAsync(order.CustomerEmail, order.CustomerName, subject, body);
                
                _logger.LogInformation("Order placed email sent to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order placed email to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
        }

        public async Task SendOrderCompletedAsync(Order order)
        {
            try
            {
                var subject = $"Order Completed - GadgetHub Order #{order.OrderId}";
                var body = GenerateOrderCompletedHtml(order);
                
                await SendEmailAsync(order.CustomerEmail, order.CustomerName, subject, body);
                
                _logger.LogInformation("Order completed email sent to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order completed email to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
        }

        public async Task SendOrderUpdateAsync(Order order, string message)
        {
            try
            {
                var subject = $"Order Update - GadgetHub Order #{order.OrderId}";
                var body = GenerateOrderUpdateHtml(order, message);
                
                await SendEmailAsync(order.CustomerEmail, order.CustomerName, subject, body);
                
                _logger.LogInformation("Order update email sent to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order update email to {CustomerEmail} for Order #{OrderId}", 
                    order.CustomerEmail, order.OrderId);
            }
        }

        private async Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody)
        {
            try
            {
                // Check if real email credentials are configured
                var hasRealCredentials = !string.IsNullOrEmpty(_configuration["Email:Username"]) &&
                                       _configuration["Email:Username"] != "your-email@gmail.com" &&
                                       _configuration["Email:Username"] != "development@gadgethub.com" &&
                                       !string.IsNullOrEmpty(_configuration["Email:Password"]) &&
                                       _configuration["Email:Password"] != "your-app-password" &&
                                       _configuration["Email:Password"] != "development-password";

                if (hasRealCredentials)
                {
                    // Send actual email
                    _logger.LogInformation("Sending real email to {ToEmail} with subject: {Subject}", toEmail, subject);
                    
                    var fromEmail = _configuration["Email:FromEmail"] ?? _configuration["Email:Username"] ?? "noreply@gadgethub.com";
                    var fromName = _configuration["Email:FromName"] ?? "GadgetHub";
                    
                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail, fromName),
                        Subject = subject,
                        Body = htmlBody,
                        IsBodyHtml = true
                    };
                    
                    mailMessage.To.Add(new MailAddress(toEmail, toName));
                    
                    await _smtpClient.SendMailAsync(mailMessage);
                    _logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
                }
                else
                {
                    // In development or with dummy credentials, log and save to file
                    _logger.LogInformation("=== EMAIL SIMULATION (No real credentials configured) ===");
                    _logger.LogInformation("To: {ToEmail} ({ToName})", toEmail, toName);
                    _logger.LogInformation("Subject: {Subject}", subject);
                    _logger.LogInformation("=== END EMAIL SIMULATION ===");
                    
                    // Also save to a file for testing
                    var emailsDir = Path.Combine(Directory.GetCurrentDirectory(), "emails");
                    Directory.CreateDirectory(emailsDir);
                    
                    var fileName = $"email_{DateTime.Now:yyyyMMdd_HHmmss}_{toEmail.Replace("@", "_at_").Replace(".", "_")}.html";
                    var filePath = Path.Combine(emailsDir, fileName);
                    
                    var fullHtml = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>{subject}</title>
</head>
<body>
    <h2>Email Details</h2>
    <p><strong>To:</strong> {toName} &lt;{toEmail}&gt;</p>
    <p><strong>Subject:</strong> {subject}</p>
    <p><strong>Sent:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
    <hr>
    {htmlBody}
</body>
</html>";
                    
                    await File.WriteAllTextAsync(filePath, fullHtml);
                    _logger.LogInformation("Email saved to file: {FilePath}", filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {ToEmail}. Error: {ErrorMessage}", toEmail, ex.Message);
                throw;
            }
        }

        private string GenerateOrderConfirmationHtml(Order order)
        {
            var sb = new StringBuilder();
            sb.AppendLine($@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea, #764ba2); color: white; padding: 20px; border-radius: 10px 10px 0 0;'>
        <h1 style='margin: 0; font-size: 24px;'>🎉 Order Confirmed!</h1>
        <p style='margin: 5px 0 0 0; font-size: 16px;'>Thank you for your order, {order.CustomerName}!</p>
    </div>
    
    <div style='background: #f8f9ff; padding: 20px; border: 1px solid #e0e4ff;'>
        <h2 style='color: #667eea; margin-top: 0;'>Order Details</h2>
        <p><strong>Order Number:</strong> #{order.OrderId}</p>
        <p><strong>Order Date:</strong> {order.OrderDate:MMMM dd, yyyy}</p>
        <p><strong>Total Amount:</strong> LkR{order.TotalAmount:F2}</p>
        <p><strong>Status:</strong> {GetStatusText(order.Status)}</p>
        
        <h3 style='color: #667eea; margin-top: 20px;'>Items Ordered:</h3>
        <div style='background: white; padding: 15px; border-radius: 5px; border: 1px solid #e0e4ff;'>
");

            foreach (var item in order.OrderItems)
            {
                sb.AppendLine($@"
            <div style='border-bottom: 1px solid #f0f0f0; padding: 10px 0; display: flex; justify-content: space-between;'>
                <div>
                    <strong>{item.ProductName}</strong><br>
                    <small>SKU: {item.ProductSku}</small><br>
                    <small>Quantity: {item.Quantity}</small>
                </div>
                <div style='text-align: right;'>
                    <strong> LKR{item.TotalPrice:F2}</strong>
                </div>
            </div>");
            }

            sb.AppendLine($@"
        </div>
        
        <h3 style='color: #667eea; margin-top: 20px;'>Shipping Address:</h3>
        <div style='background: white; padding: 15px; border-radius: 5px; border: 1px solid #e0e4ff;'>
            {order.ShippingAddress.Replace("\n", "<br>")}
        </div>
        
        <div style='background: #e8f2ff; padding: 15px; border-radius: 5px; margin-top: 20px;'>
            <h3 style='color: #667eea; margin-top: 0;'>What's Next?</h3>
            <p>� We're processing your order and sourcing your items</p>
            <p>✅ Our team will prepare your order for shipment</p>
            <p>📧 You'll receive updates as your order progresses</p>
            <p>🚚 Expected processing time: 24-48 hours</p>
        </div>
        
        <p style='margin-top: 20px; text-align: center; color: #666;'>
            Questions? Contact us at <a href='mailto:support@gadgethub.com' style='color: #667eea;'>support@gadgethub.com</a>
        </p>
    </div>
</div>");

            return sb.ToString();
        }

        private string GenerateQuotationReceivedHtml(Order order, List<Quotation> quotations)
        {
            var sb = new StringBuilder();
            sb.AppendLine($@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea, #764ba2); color: white; padding: 20px; border-radius: 10px 10px 0 0;'>
        <h1 style='margin: 0; font-size: 24px;'>📊 Quotations Received!</h1>
        <p style='margin: 5px 0 0 0; font-size: 16px;'>Order #{order.OrderId} - Processing Update</p>
    </div>
    
    <div style='background: #f8f9ff; padding: 20px; border: 1px solid #e0e4ff;'>
        <h2 style='color: #667eea; margin-top: 0;'>Great News!</h2>
        <p>We've received {quotations.Count} quotation(s) from our distributor partners. Our system is now selecting the best option for you based on price and delivery time.</p>
        
        <h3 style='color: #667eea;'>Quotations Summary:</h3>");

            foreach (var quotation in quotations.OrderBy(q => q.TotalPrice))
            {
                sb.AppendLine($@"
        <div style='background: white; padding: 15px; margin: 10px 0; border-radius: 5px; border: 1px solid #e0e4ff;'>
            <div style='display: flex; justify-content: space-between; align-items: center;'>
                <div>
                    <strong>{quotation.DistributorName}</strong><br>
                    <small>Delivery: {quotation.EstimatedDeliveryDays} days</small>
                </div>
                <div style='text-align: right;'>
                    <strong style='font-size: 18px; color: #667eea;'>${quotation.TotalPrice:F2}</strong>
                </div>
            </div>
        </div>");
            }

            sb.AppendLine($@"
        <div style='background: #e8f2ff; padding: 15px; border-radius: 5px; margin-top: 20px;'>
            <h3 style='color: #667eea; margin-top: 0;'>Next Steps</h3>
            <p>✅ Our system will automatically select the best quotation</p>
            <p>🏪 We'll place your order with the selected distributor</p>
            <p>📧 You'll receive confirmation once your order is placed</p>
            <p>⏱️ This process typically takes just a few minutes</p>
        </div>
        
        <p style='margin-top: 20px; text-align: center; color: #666;'>
            Questions? Contact us at <a href='mailto:support@gadgethub.com' style='color: #667eea;'>support@gadgethub.com</a>
        </p>
    </div>
</div>");

            return sb.ToString();
        }

        private string GenerateOrderPlacedHtml(Order order, Quotation selectedQuotation)
        {
            var sb = new StringBuilder();
            sb.AppendLine($@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #48bb78, #38a169); color: white; padding: 20px; border-radius: 10px 10px 0 0;'>
        <h1 style='margin: 0; font-size: 24px;'>🎯 Order Processing!</h1>
        <p style='margin: 5px 0 0 0; font-size: 16px;'>Order #{order.OrderId} - Your order is being prepared</p>
    </div>
    
    <div style='background: #f0fff4; padding: 20px; border: 1px solid #c6f6d5;'>
        <h2 style='color: #38a169; margin-top: 0;'>Great News!</h2>
        <p>Your order has been confirmed and is now being prepared for shipment.</p>
        
        <div style='background: white; padding: 20px; border-radius: 10px; border: 1px solid #c6f6d5; margin: 20px 0;'>
            <h3 style='color: #38a169; margin-top: 0;'>Order Details</h3>
            <div style='display: flex; justify-content: space-between; align-items: center;'>
                <div>
                    <strong style='font-size: 18px;'>Your Order Total</strong><br>
                    <span>Estimated Delivery: {selectedQuotation.EstimatedDeliveryDays} business days</span><br>
                    <span>Expected Delivery Date: {order.EstimatedDeliveryDate?.ToString("MMMM dd, yyyy") ?? "To be confirmed"}</span>
                </div>
                <div style='text-align: right;'>
                    <div style='background: #38a169; color: white; padding: 10px 15px; border-radius: 5px;'>
                        <strong style='font-size: 20px;'>LKR{order.TotalAmount:F2}</strong>
                    </div>
                </div>
            </div>
        </div>
        
        <h3 style='color: #38a169;'>Items in Your Order</h3>
        <div style='background: white; padding: 15px; border-radius: 5px; border: 1px solid #c6f6d5;'>
");

            foreach (var item in order.OrderItems)
            {
                sb.AppendLine($@"
            <div style='border-bottom: 1px solid #f0f0f0; padding: 10px 0; display: flex; justify-content: space-between;'>
                <div>
                    <strong>{item.ProductName}</strong><br>
                    <small>SKU: {item.ProductSku} | Qty: {item.Quantity}</small>
                </div>
                <div style='text-align: right;'>
                    <strong>LKR{item.TotalPrice:F2}</strong>
                </div>
            </div>");
            }

            sb.AppendLine($@"
        </div>
        
        <div style='background: #e6fffa; padding: 15px; border-radius: 5px; margin-top: 20px; border-left: 4px solid #38a169;'>
            <h3 style='color: #38a169; margin-top: 0;'>What Happens Next?</h3>
            <p>📦 Your items are being prepared for shipment</p>
            <p>📋 You'll receive tracking information once shipped</p>
            <p>🚚 Estimated delivery: {selectedQuotation.EstimatedDeliveryDays} business days</p>
            <p>📧 We'll keep you updated throughout the process</p>
        </div>
        
        <p style='margin-top: 20px; text-align: center; color: #666;'>
            Track your order or contact us at <a href='mailto:support@gadgethub.com' style='color: #38a169;'>support@gadgethub.com</a>
        </p>
    </div>
</div>");

            return sb.ToString();
        }

        private string GenerateOrderCompletedHtml(Order order)
        {
            var sb = new StringBuilder();
            sb.AppendLine($@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #9f7aea, #805ad5); color: white; padding: 20px; border-radius: 10px 10px 0 0;'>
        <h1 style='margin: 0; font-size: 24px;'>🎉 Order Delivered!</h1>
        <p style='margin: 5px 0 0 0; font-size: 16px;'>Order #{order.OrderId} has been completed</p>
    </div>
    
    <div style='background: #faf5ff; padding: 20px; border: 1px solid #e9d8fd;'>
        <h2 style='color: #805ad5; margin-top: 0;'>Thank You!</h2>
        <p>Your order has been successfully delivered. We hope you're happy with your purchase!</p>
        
        <div style='background: white; padding: 20px; border-radius: 10px; border: 1px solid #e9d8fd; margin: 20px 0;'>
            <h3 style='color: #805ad5; margin-top: 0;'>Order Summary</h3>
            <p><strong>Order Number:</strong> #{order.OrderId}</p>
            <p><strong>Total Amount:</strong> LKR{order.TotalAmount:F2}</p>
            <p><strong>Delivery Date:</strong> {DateTime.Now:MMMM dd, yyyy}</p>
        </div>
        
        <div style='background: #f0e6ff; padding: 15px; border-radius: 5px; margin-top: 20px;'>
            <h3 style='color: #805ad5; margin-top: 0;'>We'd Love Your Feedback!</h3>
            <p>⭐ Rate your experience with GadgetHub</p>
            <p>💬 Share your thoughts about our service</p>
            <p>🛍️ Browse our latest products for future orders</p>
        </div>
        
        <p style='margin-top: 20px; text-align: center; color: #666;'>
            Thank you for choosing GadgetHub! <a href='mailto:support@gadgethub.com' style='color: #805ad5;'>Contact us</a> anytime.
        </p>
    </div>
</div>");

            return sb.ToString();
        }

        private string GenerateOrderUpdateHtml(Order order, string message)
        {
            return $@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea, #764ba2); color: white; padding: 20px; border-radius: 10px 10px 0 0;'>
        <h1 style='margin: 0; font-size: 24px;'>📢 Order Update</h1>
        <p style='margin: 5px 0 0 0; font-size: 16px;'>Order #{order.OrderId} Status Update</p>
    </div>
    
    <div style='background: #f8f9ff; padding: 20px; border: 1px solid #e0e4ff;'>
        <h2 style='color: #667eea; margin-top: 0;'>Update Details</h2>
        <div style='background: white; padding: 20px; border-radius: 10px; border: 1px solid #e0e4ff;'>
            <p>{message}</p>
        </div>
        
        <div style='margin-top: 20px;'>
            <p><strong>Current Status:</strong> {GetStatusText(order.Status)}</p>
            <p><strong>Order Total:</strong> ${order.TotalAmount:F2}</p>
        </div>
        
        <p style='margin-top: 20px; text-align: center; color: #666;'>
            Questions? Contact us at <a href='mailto:support@gadgethub.com' style='color: #667eea;'>support@gadgethub.com</a>
        </p>
    </div>
</div>";
        }

        private string GetStatusText(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "Order Received",
                OrderStatus.QuotationRequested => "Processing",
                OrderStatus.QuotationReceived => "Being Prepared",
                OrderStatus.OrderPlaced => "In Fulfillment",
                OrderStatus.Completed => "Delivered",
                _ => "Processing"
            };
        }

        public void Dispose()
        {
            _smtpClient?.Dispose();
        }
    }
}
