namespace MVVMARC;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(MVVMARC.Views.MainPage), typeof(MVVMARC.Views.MainPage));
        Routing.RegisterRoute(nameof(MVVMARC.Views.ContactsPage), typeof(MVVMARC.Views.ContactsPage));
        Routing.RegisterRoute(nameof(MVVMARC.Views.ContactDetailsPage), typeof(MVVMARC.Views.ContactDetailsPage));
    }
}
