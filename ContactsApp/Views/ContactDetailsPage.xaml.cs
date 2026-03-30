using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ContactDetailsPage : ContentPage
{
	public ContactDetailsPage()
	{
		InitializeComponent();
        BindingContext = new ContactDetailsViewModel();
    }
}