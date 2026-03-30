using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactsApp.ViewModels;

[QueryProperty(nameof(SelectedContact), "SelectedContact")]

public partial class ContactDetailsViewModel : ViewModel
{
    [ObservableProperty]
    Models.Contact selectedContact;

    [RelayCommand]
    async Task Back()
    {
        await Shell.Current.GoToAsync("..");
    }
}