using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ContactModel = MVVMARC.Models.Contact;

namespace MVVMARC.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly ObservableCollection<ContactModel> _contacts;

    public MainPageViewModel(ObservableCollection<ContactModel> contacts)
    {
        _contacts = contacts;
    }

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string phoneNumber = string.Empty;
    [ObservableProperty] private string description = string.Empty;

    [RelayCommand]
    private async Task SaveContact()
    {
        var newContact = new ContactModel
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        };

        _contacts.Add(newContact);

        await Shell.Current.GoToAsync(nameof(MVVMARC.Views.ContactsPage));
    }
}
