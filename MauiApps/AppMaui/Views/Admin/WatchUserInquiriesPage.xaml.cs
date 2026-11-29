using ViewModels.Admin;

namespace Views.Admin;

public partial class WatchUserInquiriesPage : ContentPage
{
    public WatchUserInquiriesPage() : this(new WatchUserInquiriesViewModel()) { }
    public WatchUserInquiriesPage(WatchUserInquiriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}