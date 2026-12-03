using ViewModels;
using ViewModels.User;

namespace Views.Discounts;

public partial class WatchAllClubMembershipPage : ContentPage
{
    public WatchAllClubMembershipPage() : this(new WatchAllClubMembershipViewModel()) { }
    public WatchAllClubMembershipPage(WatchAllClubMembershipViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}