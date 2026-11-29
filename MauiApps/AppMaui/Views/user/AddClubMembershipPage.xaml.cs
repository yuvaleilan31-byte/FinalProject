using ViewModels;
using ViewModels.User;

namespace Views.Discounts;

public partial class AddClubMembershipPage : ContentPage
{
    public AddClubMembershipPage() : this(new AddClubMembershipViewModel()) { }
    public AddClubMembershipPage(AddClubMembershipViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}