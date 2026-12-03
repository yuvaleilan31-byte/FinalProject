using ViewModels;
using ViewModels.User;

namespace Views.Discounts;

public partial class AddGiftCardPage : ContentPage
{
    public AddGiftCardPage() : this(new AddGiftCardViewModel()) { }
    public AddGiftCardPage(AddGiftCardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}