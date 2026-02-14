using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe.Checkout;
using System.Threading.Tasks;

namespace CinemaTecikets.Api.Areas.Customer.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Cutomer")]
    [Authorize]
    public class ChackOutController : ControllerBase
    {
        private readonly IEmailSender _emailSender;

        public IUnitOfWork _UnitOfWork { get; }
        public UserManager<ApplicationUser> _UserManager { get; }

        public ChackOutController(IUnitOfWork unitOfWork, IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            _UnitOfWork = unitOfWork;
            _emailSender = emailSender;
            _UserManager = userManager;
        }


        [HttpGet    ("{id}")]
        public async Task<IActionResult> PaymentSuccess(int id)
        {
            var order = await _UnitOfWork.Orderrepository.GetOneAsync(e => e.Id == id);

            if (order is null) return NotFound();

            var User = await _UserManager.FindByIdAsync(order.ApplicationUserId);

            if (User is null) return NotFound();

            // Send Email

            await _emailSender.SendEmailAsync(
                User.Email!,
               "Plese Order Successfully",
               $"<h1>thanks Plese Order Successfully - {order.TotalPrice}</h1>");

            var service = new SessionService();
            var trnsaction = service.Get(order.Sesstionid);

            order.OrderStutas = OrderStutas.InProcessing;
            order.TransactionId = trnsaction.PaymentIntentId;

            // transfer card to OrderItem

            var cart = await _UnitOfWork.Cartrepository.GetAsync(e => e.ApplicationUserId == User.Id,
                include: new Expression<Func<Cart, object>>[]
                {
            c => c.Movie
                });

            List<OrderItem> orderItems = cart.Select(e => new OrderItem()
            {
                MovieId = e.MovieId,
                Count = e.Count,
                Price = e.price,
                OrderId = id
            }).ToList();

            _UnitOfWork.OrdetItemRapositoy.AddRange(orderItems);

            await _UnitOfWork.CommitAsync();

            //Decrease Movie In Move Table

            foreach (var item in cart)
            {
                item.Movie.Quantity -= item.Count;
            }

            // Remove Cart

            foreach (var item in cart)
            {
                _UnitOfWork.Cartrepository.Remove(item);
            }

            await _UnitOfWork.CommitAsync();

            return Ok(new
            {
                Success = "Payment Successfully"
            });
        }
    }
}
