namespace TicketsClient
{
    // אירוע בצד הלקוח - השדות שמוצגים למשתמש
    public class EventModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime EventDate { get; set; }
        public decimal BasePrice { get; set; }
    }
}