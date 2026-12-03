using ViewModels;
using ViewModels.Discounts;

namespace Views.Discounts;

public partial class SearchDiscountsPage : ContentPage
{
    public SearchDiscountsPage() : this(new SearchDiscountsViewModel()) { }
    public SearchDiscountsPage(SearchDiscountsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}