using ViewModels;
using ViewModels.Admin;

namespace Views.Admin;

public partial class AnswerUserInquiries : ContentPage
{
    public AnswerUserInquiries() : this(new AnswerUserInquiriesViewModel()) { }
    public AnswerUserInquiries(AnswerUserInquiriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}