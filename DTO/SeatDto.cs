namespace DTO
{
    public class SeatDto
    {
        public int Id { get; set; }
        public int SeatNum { get; set; }
        public int LineNum { get; set; }
        public string Location { get; set; } = "";
        public string Display { get; set; } = "";   
    }
}