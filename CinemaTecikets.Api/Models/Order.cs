namespace CinemaTecikets.Api.Models
{
    public enum TransactionType
    {
        Visa,
        Cash
    }
    public enum OrderStutas
    {
        Pending,
        InProcessing,
        Shipped,
        Canceld,
        Completed
    }
    public class Order
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }= DateTime.Now;
        public decimal TotalPrice {  get; set; }
        public TransactionType TransactionType { get; set; }= TransactionType.Visa;
        public OrderStutas OrderStutas { get; set; }= OrderStutas.Pending;
        public string Sesstionid { get; set; }//  Problem
        public string? TransactionId { get; set; }//to refan
        public string? CarrierId { get; set; }
        public string? CarrierName { get; set; }
        public DateTime ShoppedDate { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
}
