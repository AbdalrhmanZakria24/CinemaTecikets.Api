namespace CinemaTecikets.Api.Reposatory.IRepository
{
    public interface IOrdetItemRapositoy : IRepository<OrderItem>
    {
        public void AddRange(IEnumerable<OrderItem> orderItems);
    }
}
