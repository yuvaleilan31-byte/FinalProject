using ViewModels;
using ViewModels.User;

namespace Views.Discounts;

public partial class WatchAllGiftCardsPage : ContentPage
{
    public WatchAllGiftCardsPage() : this(new WatchAllGiftCardsViewModel()) { }
    public WatchAllGiftCardsPage(WatchAllGiftCardsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}