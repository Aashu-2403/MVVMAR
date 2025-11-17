using System.Collections.ObjectModel;
using ContactModel = MVVMARC.Models.Contact;

namespace MVVMARC;

public partial class App : Application
{
    // ✅ Use alias to avoid ambiguity with MAUI's Contact class
    public static ObservableCollection<ContactModel> ContactList { get; } = new();

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
