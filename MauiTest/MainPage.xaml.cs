using MauiTest.ViewModel;


namespace MauiTest
{
    public partial class MainPage : ContentPage
    {


        public MainPage(MainViewModel vm)
        {
            InitializeComponent();

            BindingContext = vm;
        }

    }
}
