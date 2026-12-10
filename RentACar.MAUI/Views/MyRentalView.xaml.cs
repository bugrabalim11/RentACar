using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class MyRentalView : ContentPage
{
    private readonly MyRentalViewModel _myRentalViewModel;
    public MyRentalView(MyRentalViewModel myRentalViewModel)
    {
        InitializeComponent();
        BindingContext = myRentalViewModel;
        _myRentalViewModel = myRentalViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _myRentalViewModel.LoadMyRentalsAsync();
    }
}