using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class RegisterView : ContentPage
{
	public RegisterView(RegisterViewModel registerViewModel)
	{
		InitializeComponent();
		BindingContext = registerViewModel;
	}
}