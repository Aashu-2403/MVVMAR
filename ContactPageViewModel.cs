using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ContactModel = MVVMARC.Models.Contact;

namespace MVVMARC.ViewModels;

public partial class ContactsPageViewModel : ObservableObject
{
    public ObservableCollection<ContactModel> Contacts { get; }

    public ContactsPageViewModel(ObservableCollection<ContactModel> contacts)
    {
        Contacts = contacts;
    }

    [RelayCommand]
    private async Task SelectContact(ContactModel contact)
    {
        if (contact is null) return;

        var navParams = new Dictionary<string, object>
        {
            { "SelectedContact", contact }
        };

        await Shell.Current.GoToAsync(nameof(MVVMARC.Views.ContactDetailsPage), navParams);
    }

    [RelayCommand]
    private async Task AddNewContact()
    {
        await Shell.Current.GoToAsync(nameof(MVVMARC.Views.MainPage));
    }
}
