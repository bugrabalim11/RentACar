using Microsoft.Extensions.Logging;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Services.Concrete;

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
            builder.Services.AddHttpClient<IAuthService, AuthService>(client =>
            {
                // Android emülatörü yerel makineye 10.0.2.2 üzerinden erişir.
                client.BaseAddress = new Uri("https://10.0.2.2:7085/");
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
#if DEBUG
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
                return handler;
            });

            builder.Services.AddHttpClient<ICarService, CarService>(client =>
            {
                client.BaseAddress = new Uri("https://10.0.2.2:7085/");
            })
           .AddHttpMessageHandler<Handlers.AuthHeaderHandler>()
           .ConfigurePrimaryHttpMessageHandler(() =>
           {
               var handler = new HttpClientHandler();
#if DEBUG
               handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
               return handler;
           });

            builder.Services.AddHttpClient<IRentalService, RentalService>(client =>
            {
                client.BaseAddress = new Uri("https://10.0.2.2:7085/");
            })
           .AddHttpMessageHandler<Handlers.AuthHeaderHandler>()
           .ConfigurePrimaryHttpMessageHandler(() =>
           {
               var handler = new HttpClientHandler();
#if DEBUG
               handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
               return handler;
           });

            builder.Services.AddHttpClient<IUserService, UserService>(client =>
            {
                client.BaseAddress = new Uri("https://10.0.2.2:7085/");
            })
           .AddHttpMessageHandler<Handlers.AuthHeaderHandler>()
           .ConfigurePrimaryHttpMessageHandler(() =>
           {
               var handler = new HttpClientHandler();
#if DEBUG
               handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
               return handler;
           });

            builder.Services.AddHttpClient<IOfficeService, OfficeService>(client =>
            {
                client.BaseAddress = new Uri("https://10.0.2.2:7085/");
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
#if DEBUG
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
                return handler;
            });

            builder.Services.AddTransient<Handlers.AuthHeaderHandler>();
            builder.Services.AddTransient<ViewModels.LoginViewModel>();
            builder.Services.AddTransient<Views.LoginView>();
            builder.Services.AddTransient<ViewModels.DashboardViewModel>();
            builder.Services.AddTransient<Views.DashboardView>();
            builder.Services.AddTransient<ViewModels.CarDetailViewModel>();
            builder.Services.AddTransient<Views.CarDetailView>();
            builder.Services.AddTransient<ViewModels.RentalViewModel>();
            builder.Services.AddTransient<Views.RentalView>();
            builder.Services.AddTransient<ViewModels.RegisterViewModel>();
            builder.Services.AddTransient<Views.RegisterView>();
            builder.Services.AddTransient<ViewModels.ProfileViewModel>();
            builder.Services.AddTransient<Views.ProfileView>();
            builder.Services.AddTransient<ViewModels.RentalDetailViewModel>();
            builder.Services.AddTransient<Views.RentalDetailView>();
            builder.Services.AddTransient<ViewModels.MyRentalViewModel>();
            builder.Services.AddTransient<Views.MyRentalView>();
            builder.Services.AddTransient<ViewModels.PersonalInfoViewModel>();
            builder.Services.AddTransient<Views.PersonalInfoView>();

            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<ITokenService, TokenService>();

            return builder.Build();
        }
    }
}
