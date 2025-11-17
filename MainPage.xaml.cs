using Syncfusion.Maui.Scheduler;

namespace MyMauiCalendar
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            
            // Подписываемся на сообщения от меню
            MessagingCenter.Subscribe<CalendarMenuFlyout, SchedulerView>(
                this, "ChangeView", (sender, view) =>
                {
                    scheduler.View = view;
                });
        }
    }
}