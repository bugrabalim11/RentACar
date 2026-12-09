using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class RentalDetailView : ContentPage
{
    public RentalDetailView(RentalDetailViewModel rentalDetailViewModel)
    {
        InitializeComponent();
        BindingContext = rentalDetailViewModel;
    }
}