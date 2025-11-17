namespace MVVMARC.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage()
    {
        InitializeComponent();
        BindingContext = new MVVMARC.ViewModels.ContactDetailsViewModel();
    }
}
