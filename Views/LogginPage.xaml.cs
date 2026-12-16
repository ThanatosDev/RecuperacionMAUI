using RecuperaciónMAUI.ViewModels;

namespace RecuperaciónMAUI.Views;

public partial class LogginPage : ContentPage
{
	public LogginPage(UserViewModel userViewModel)
	{
		InitializeComponent();
		BindingContext = userViewModel;
	}

    private void LoginButton_Clicked(object sender, EventArgs e)
    {
        // 1. Valiate that all the fields are complete

		// 2. Send the POST request
    }
}