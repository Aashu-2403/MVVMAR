namespace MVVMARC.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        BindingContext = new MVVMARC.ViewModels.ContactsPageViewModel(MVVMARC.App.ContactList);
    }
}
