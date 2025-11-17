using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactModel = MVVMARC.Models.Contact;

namespace MVVMARC.ViewModels;

// ✅ Use alias to avoid ambiguity with MAUI's Contact class
[QueryProperty(nameof(SelectedContact), "SelectedContact")]
public partial class ContactDetailsViewModel : ObservableObject
{
    [ObservableProperty]
    private ContactModel selectedContact = new();

    [RelayCommand]
    private async Task GoBack()
    {
        await Shell.Current.GoToAsync("..");
    }
}
