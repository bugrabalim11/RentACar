using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class PersonalInfoView : ContentPage
{
    private readonly PersonalInfoViewModel _personalInfoViewModel;
    public PersonalInfoView(PersonalInfoViewModel personalInfoViewModel)
    {
        InitializeComponent();
        _personalInfoViewModel = personalInfoViewModel;
        BindingContext = _personalInfoViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _personalInfoViewModel.LoadProfileAsync();
    }
}