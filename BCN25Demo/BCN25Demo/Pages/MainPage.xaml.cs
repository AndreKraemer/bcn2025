using BCN25Demo.Models;
using BCN25Demo.PageModels;

namespace BCN25Demo.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}