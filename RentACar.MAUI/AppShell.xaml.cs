using RentACar.MAUI.Views;

namespace RentACar.MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CarDetailView), typeof(CarDetailView));
            Routing.RegisterRoute(nameof(RentalView), typeof(RentalView));
            Routing.RegisterRoute(nameof(LoginView), typeof(LoginView));
            Routing.RegisterRoute(nameof(RegisterView), typeof(RegisterView));
            Routing.RegisterRoute(nameof(RentalDetailView), typeof(RentalDetailView));
            Routing.RegisterRoute(nameof(MyRentalView), typeof(MyRentalView));
            Routing.RegisterRoute(nameof(PersonalInfoView), typeof(PersonalInfoView));
            Routing.RegisterRoute(nameof(ChangePasswordView), typeof(ChangePasswordView));
            Routing.RegisterRoute(nameof(ContactView), typeof(ContactView));
        }
    }
}
