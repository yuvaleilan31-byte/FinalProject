using ViewModels.User;

namespace Views.Discounts;

public partial class DiscountsForYouPage : ContentPage
{
    public DiscountsForYouPage() : this(new DiscountsForYouViewModel()) { }
    public DiscountsForYouPage(DiscountsForYouViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}