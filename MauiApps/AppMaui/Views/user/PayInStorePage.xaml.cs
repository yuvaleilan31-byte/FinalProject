using ViewModels;
using ViewModels.User;

namespace Views;

public partial class PayInStorePage : ContentPage
{
    public PayInStorePage() : this(new PayInStoreViewModel()) { }
    public PayInStorePage(PayInStoreViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}