using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class ContactView : ContentPage
{
    private readonly ContactViewModel _contactViewModel;
    public ContactView(ContactViewModel contactViewModel)
    {
        InitializeComponent();
        _contactViewModel = contactViewModel;
        BindingContext = _contactViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _contactViewModel.LoadContactInfosAsync();
    }
}