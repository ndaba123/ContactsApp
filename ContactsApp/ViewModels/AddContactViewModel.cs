using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Services;

namespace ContactsApp.ViewModels;

public partial class AddContactViewModel : ViewModel
{
    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string phoneNumber = "";

    [ObservableProperty]
    private string description = "";

    [RelayCommand]
    async Task SaveContact()
    {
        Models.Contact newContact = new Models.Contact
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        };

        ContactRepository.Contacts.Add(newContact);

        Name = "";
        Email = "";
        PhoneNumber = "";
        Description = "";

        await Shell.Current.GoToAsync(nameof(Views.ContactsPage));
    }
}