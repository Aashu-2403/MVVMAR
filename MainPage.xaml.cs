namespace MVVMARC.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MVVMARC.ViewModels.MainPageViewModel(MVVMARC.App.ContactList);
    }
}

