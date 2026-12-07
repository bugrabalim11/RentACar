using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class ProfileView : ContentPage
{
    private readonly ProfileViewModel _profileViewModel;
    public ProfileView(ProfileViewModel profileViewModel)
    {
        InitializeComponent();
        BindingContext = profileViewModel;
        _profileViewModel = profileViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _profileViewModel.LoadProfileAsync();
    }
}