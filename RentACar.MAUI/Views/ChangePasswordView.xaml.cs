using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class ChangePasswordView : ContentPage
{
    public ChangePasswordView(ChangePasswordViewModel changePasswordViewModel)
    {
        InitializeComponent();
        BindingContext = changePasswordViewModel;
    }
}