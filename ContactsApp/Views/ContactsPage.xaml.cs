using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ContactsPage : ContentPage
{
	public ContactsPage()
	{
		InitializeComponent();
        BindingContext = new ContactsViewModel();
    }
}