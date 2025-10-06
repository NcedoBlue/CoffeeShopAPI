using ClothingWebsiteAPI.Data;
using ClothingWebsiteAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;

namespace ClothingWebsiteAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public OrdersController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

       // [HttpPost]
      // public async Task<IActionResult> CreateOrder([FromBody] OrderDetail order)
      //  {
         //   _context.Orders.Add(order);
         //   await _context.SaveChangesAsync();

         //   await SendEmail(order);

         //   return Ok(new { message = "Order received!" });
       // }

        private async Task SendEmail(OrderDetail order)
        {
            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("your@gmail.com", "your-app-password"),
                EnableSsl = true
            };

            var message = new MailMessage("your@gmail.com", "your@gmail.com")
            {
                Subject = "New Order",
                Body = $"New order from {order.CustomerName} - Total: R{order.TotalAmount}",
            };

            await smtp.SendMailAsync(message);
        }
    }

}
