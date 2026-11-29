using ViewModels;
using ViewModels.User;

namespace Views.user;

public partial class UpdateUserDetailsPage : ContentPage
{
    public UpdateUserDetailsPage() : this(new UpdateUserDetailsViewModel()) { }
    public UpdateUserDetailsPage(UpdateUserDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}