using System.Collections.ObjectModel;

namespace TicketsClient
{
    // רשימת האירועים בזיכרון (בינתיים, עד שנתחבר לשרת)
    public static class EventsStore
    {
        // ObservableCollection = רשימה שמעדכנת את המסך אוטומטית כשמוסיפים לה פריט
        public static ObservableCollection<EventModel> Events { get; } = new()
        {
            new EventModel { Id = 1, Title = "ערב התרמה", Description = "ערב התרמה שנתי",
                             EventDate = new DateTime(2026, 12, 20, 20, 0, 0), BasePrice = 100 },
            new EventModel { Id = 2, Title = "הצגת ילדים", Description = "הצגה לכל המשפחה",
                             EventDate = new DateTime(2027, 1, 5, 17, 0, 0), BasePrice = 60 },
            new EventModel { Id = 3, Title = "קונצרט חנוכה", Description = null,
                             EventDate = new DateTime(2026, 12, 28, 19, 30, 0), BasePrice = 80 }
        };
    }
}