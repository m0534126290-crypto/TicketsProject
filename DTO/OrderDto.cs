namespace DTO
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int EventId { get; set; }
        public int SeatId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";   // Pending = שמור, Paid = שולם
        public DateTime? ExpiresAt { get; set; } = DateTime.Now.AddMinutes(10);
    }
}