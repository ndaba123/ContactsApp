using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Services;
using System.Collections.ObjectModel;

namespace ContactsApp.ViewModels;

public partial class ContactsViewModel : ViewModel
{
    public ObservableCollection<Models.Contact> Contacts => ContactRepository.Contacts;

    [ObservableProperty]
    Models.Contact selectedContact;

    partial void OnSelectedContactChanged(Models.Contact value)
    {
        if (value != null)
        {
            OpenDetailsCommand.Execute(value);
        }
    }

    [RelayCommand]
    async Task OpenDetails(Models.Contact contact)
    {
        var parameter = new Dictionary<string, object>
        {
            { "SelectedContact", contact }
        };

        await Shell.Current.GoToAsync(nameof(Views.ContactDetailsPage), parameter);

        SelectedContact = null;
    }

    [RelayCommand]
    async Task GoAdd()
    {
        await Shell.Current.GoToAsync("//AddContactPage");
    }
}