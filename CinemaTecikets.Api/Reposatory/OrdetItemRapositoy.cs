

namespace CinemaTecikets.Api.Reposatory
{
    public class OrdetItemRapositoy : Repository<OrderItem>, IOrdetItemRapositoy
    {
        private ApplicationDbContext _context;
        public OrdetItemRapositoy(ApplicationDbContext context):base(context) 
        {
            _context = context;
        }
        public void AddRange(IEnumerable<OrderItem> orderItems)
        {
            _context.AddRange(orderItems);
        }
    }
}
