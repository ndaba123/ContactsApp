using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class AddContactPage : ContentPage
{
	public AddContactPage()
	{
        InitializeComponent();
        BindingContext = new AddContactViewModel();
    }
}