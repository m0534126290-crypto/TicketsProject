using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TicketsClient
{
    /// <summary>
    /// Interaction logic for EventsListWindow.xaml
    /// </summary>
    public partial class EventsListWindow : Window
    {
        public EventsListWindow()
        {
            InitializeComponent();
            EventsGrid.ItemsSource = EventsStore.Events;
        }
    }
}
