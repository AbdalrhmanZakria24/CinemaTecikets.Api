using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow.ValueContentAnalysis;
using Stripe.Checkout;
using System.Security.Claims;

namespace CinemaTecikets.Api.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class CartsController : ControllerBase
    {
        public IUnitOfWork _UnitOfWork { get; }
        public UserManager<ApplicationUser> _UserMang { get; }

        public CartsController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userMang)
        {
            _UnitOfWork = unitOfWork;
            _UserMang = userMang;
        }
        [HttpPost("GetInfo")]
        public async Task<IActionResult> GetInfo(string? promoCode = null)
        {
            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (UserId is null)
                return NotFound();

            var user = await _UserMang.FindByIdAsync(UserId);

            if (user is null) return NotFound();

            var filmincart = await _UnitOfWork.Cartrepository.GetAsync(s => s.ApplicationUserId == user.Id
            , include: new Expression<Func<Cart, object>>[]
        {
            c => c.Movie,
            c => c.Movie.SupImgs,
            c => c.Movie.Actors,
            c => c.Movie.Category,
            c => c.Movie.Cinema
        });

            var ErrorModel = new ErrorModel();
            if (promoCode is not null)
            {
                var Promotion = await _UnitOfWork.Promotionrepository.GetOneAsync(p => p.Code == promoCode);

                if (Promotion is not null)
                {
                    var Movieincart = filmincart.FirstOrDefault(c => c.MovieId == Promotion.MovieId);

                    if (Movieincart is not null)
                    {
                        if (Promotion.Isvalid && Promotion.ValidTo < DateTime.UtcNow && Promotion.MaxUsing > 0)
                        {
                            Movieincart.price = Movieincart.price - (Movieincart.price * Promotion.Descount / 100);
                            Promotion.MaxUsing -= 1;
                            await _UnitOfWork.CommitAsync();

                        }
                        else
                        {
                            ErrorModel = new()
                            {
                                Code = "Invalid promo code!",
                                Description = "Invalid promo code!",
                            };
                        }

                    }

                }
                else
                {
                    ErrorModel = new()
                    {
                        Code = "Invalid promo code!",
                        Description = "Invalid promo code!",
                    };
                }
            }

            if (ErrorModel is null)
            {
                return Ok(new
                {
                    Filmincart = filmincart,
                    Succes = "Promo applied successfully!"
                });
            }
            return BadRequest(new
            {
                Error = ErrorModel
            });


        }

        [HttpPost("AddToCard/{id}")]
        public async Task<IActionResult> AddToCard(int id, CancellationToken cancellationToken, int count)
        {

            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (UserId is null)
                return NotFound();

            var user = await _UserMang.FindByIdAsync(UserId);
            var movieDb = await _UnitOfWork.MovieReposatory.GetOneAsync(m => m.Id == id);
            if (movieDb is null) return NotFound();
            if (user is null) return NotFound();

            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );

            if (cart is not null)
            {
                cart.Count += count;
            }
            else
            {
                await _UnitOfWork.Cartrepository.CreateAsync(new()
                {
                    ApplicationUserId = user.Id,
                    MovieId = id,
                    price = movieDb.Price,
                    Count = count
                }, cancellationToken);
            }


            await _UnitOfWork.CommitAsync();

            return CreatedAtAction(nameof(GetInfo), new
            {
                Success = " Ticket added to cart successfully!"
            });
        }

        [HttpPut("{id}/IncrementCount")]
        public async Task<IActionResult> IncrementCount(int id, CancellationToken cancellationToken)
        {
            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (UserId is null)
                return NotFound();

            var user = await _UserMang.FindByIdAsync(UserId);
            if (user is null) return NotFound();
            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );
            if (cart is null) return NotFound();
            cart.Count += 1;
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");
        }

        [HttpPut("{id}/DecrementCount")]
        public async Task<IActionResult> DecrementCount(int id, CancellationToken cancellationToken)
        {
            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (UserId is null)
                return NotFound();

            var user = await _UserMang.FindByIdAsync(UserId);
            if (user is null) return NotFound();
            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );
            if (cart is null) return NotFound();
            if (cart.Count > 1)
                cart.Count -= 1;
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");

        }

        [HttpPut("{id}/Delete")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (UserId is null)
                return NotFound();

            var user = await _UserMang.FindByIdAsync(UserId);
            if (user is null) return NotFound();
            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );
            if (cart is null) return NotFound();
            _UnitOfWork.Cartrepository.Remove(cart);
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");
        }

        [HttpGet("Pay")]
        public async Task<IActionResult> Pay(CancellationToken cancellationToken)
        {
            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (UserId is null)
                return NotFound();

            var user = await _UserMang.FindByIdAsync(UserId);

            if (user is null) return NotFound();


            var cart = await _UnitOfWork.Cartrepository.GetAsync(e => e.ApplicationUserId == user.Id,
                include: new Expression<Func<Cart, object>>[]
                {
                    e => e.Movie
                });

            var order= await _UnitOfWork.Orderrepository.CreateAsync(new()
            {
                TotalPrice = cart.Sum(e => e.price * e.Count),
                ApplicationUserId = user.Id,
            }, cancellationToken);

            await _UnitOfWork.CommitAsync();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/Customer/ChackOut/PaymentSuccess?orderId={order.Id}",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/Customer/ChackOut/PaymentFailed?orderId={order.Id}",

            };

            foreach (var item in cart)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Movie.Name,

                        },
                        UnitAmount = (long)item.price * 100,

                    },
                    Quantity = item.Count,
                });
            }

            var service = new SessionService();
            var session = service.Create(options);
            order.Sesstionid = session.Id;
            await _UnitOfWork.CommitAsync();
            return Ok(new
            {
                Url = session.Url
            });
        }


    }
}
