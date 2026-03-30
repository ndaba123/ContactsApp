using System.Collections.ObjectModel;
using ContactsApp.Models;

namespace ContactsApp.Services;

public static class ContactRepository
{
    public static ObservableCollection<Models.Contact> Contacts { get; } = new ObservableCollection<Models.Contact>();
}