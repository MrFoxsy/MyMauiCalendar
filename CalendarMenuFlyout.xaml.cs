using Syncfusion.Maui.Scheduler;

namespace MyMauiCalendar;

public partial class CalendarMenuFlyout : ContentPage
{
    public CalendarMenuFlyout()
    {
        InitializeComponent();
    }

    private void OnDayViewClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = false;
        MessagingCenter.Send(this, "ChangeView", SchedulerView.Day);
    }

    private void OnWorkWeekViewClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = false;
        MessagingCenter.Send(this, "ChangeView", SchedulerView.WorkWeek);
    }

    private void OnWeekViewClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = false;
        MessagingCenter.Send(this, "ChangeView", SchedulerView.Week);
    }

    private void OnMonthViewClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = false;
        MessagingCenter.Send(this, "ChangeView", SchedulerView.Month);
    }
}
