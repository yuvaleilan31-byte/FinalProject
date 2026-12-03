using ViewModels;
using ViewModels.Admin;

namespace Views.Admin;

public partial class WatchUsersPage : ContentPage
{
    public WatchUsersPage() : this(new WatchUsersViewModel()) { }
    public WatchUsersPage(WatchUsersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}