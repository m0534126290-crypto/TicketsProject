using System.Windows;
using System.Windows.Media;

namespace TicketsClient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // כפתור "הוסף אירוע"
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // בדיקות תקינות
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                ShowMessage("יש להזין שם אירוע", Brushes.Red);
                return;
            }
            if (!DatePick.SelectedDate.HasValue)          // DateTime? - בדיקה עם HasValue
            {
                ShowMessage("יש לבחור תאריך", Brushes.Red);
                return;
            }
            if (!TimeSpan.TryParseExact(TimeBox.Text, @"h\:mm", null, out TimeSpan time))
            {
                ShowMessage("יש להזין שעה תקינה, למשל 20:30", Brushes.Red);
                return;
            }
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                ShowMessage("יש להזין מחיר תקין", Brushes.Red);
                return;
            }

            // יצירת האירוע והוספה לרשימה המשותפת
            var ev = new EventModel
            {
                Id = EventsStore.Events.Count == 0 ? 1 : EventsStore.Events.Max(x => x.Id) + 1,
                Title = TitleBox.Text.Trim(),
                // אם לא הוזן תיאור - נשמר null (string?)
                Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text.Trim(),
                EventDate = DatePick.SelectedDate.Value.Date + time,  // תאריך + שעה
                BasePrice = price
            };
            EventsStore.Events.Add(ev);

            ShowMessage($"האירוע \"{ev.Title}\" נוסף בהצלחה", Brushes.Green);

            // ניקוי הטופס
            TitleBox.Text = "";
            DescriptionBox.Text = "";
            DatePick.SelectedDate = null;
            PriceBox.Text = "";
            TimeBox.Text = "";
        }

        // כפתור "הצג רשימה" - פותח את חלון הרשימה
        private void ShowListButton_Click(object sender, RoutedEventArgs e)
        {
            new EventsListWindow().Show();
        }

        private void ShowMessage(string text, Brush color)
        {
            MessageText.Text = text;
            MessageText.Foreground = color;
        }
    }
}