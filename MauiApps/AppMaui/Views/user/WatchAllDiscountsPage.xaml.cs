using ViewModels;
using ViewModels.User;

namespace Views.Discounts;

public partial class WatchAllDiscountsPage : ContentPage
{
    public WatchAllDiscountsPage() : this(new WatchAllDiscountsViewModel()) { }
    public WatchAllDiscountsPage(WatchAllDiscountsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}