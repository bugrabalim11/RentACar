using Microsoft.Extensions.Logging;
using RentACar.MAUI.Extensions;
using RentACar.MAUI.Handlers;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Services.Concrete;
using RentACar.MAUI.ViewModels;
using RentACar.MAUI.Views;

namespace RentACar.MAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            // --- DEPENDENCY INJECTION & HTTP CLIENT REGISTRATION ---
            builder.Services.AddApiClient<IAuthService, AuthService>();
            builder.Services.AddApiClient<IOfficeService, OfficeService>(requiresAuth: false);
            builder.Services.AddApiClient<ICarService, CarService>();
            builder.Services.AddApiClient<IRentalService, RentalService>();
            builder.Services.AddApiClient<IUserService, UserService>();
            builder.Services.AddApiClient<ICustomerService, CustomerService>();
            builder.Services.AddApiClient<IContactInfoService, ContactInfoService>(requiresAuth: false);
            builder.Services.AddApiClient<IContactMessageService, ContactMessageService>(requiresAuth: false);
            builder.Services.AddApiClient<ITokenRefreshService, TokenRefreshService>(requiresAuth: false);

            builder.Services.AddTransient<AuthHeaderHandler>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginView>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardView>();
            builder.Services.AddTransient<CarDetailViewModel>();
            builder.Services.AddTransient<CarDetailView>();
            builder.Services.AddTransient<RentalViewModel>();
            builder.Services.AddTransient<RentalView>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterView>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<ProfileView>();
            builder.Services.AddTransient<RentalDetailViewModel>();
            builder.Services.AddTransient<RentalDetailView>();
            builder.Services.AddTransient<MyRentalViewModel>();
            builder.Services.AddTransient<MyRentalView>();
            builder.Services.AddTransient<PersonalInfoViewModel>();
            builder.Services.AddTransient<PersonalInfoView>();
            builder.Services.AddTransient<ChangePasswordViewModel>();
            builder.Services.AddTransient<ChangePasswordView>();
            builder.Services.AddTransient<ContactViewModel>();
            builder.Services.AddTransient<ContactView>();

            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<ITokenService, TokenService>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();

            return builder.Build();
        }
    }
}
