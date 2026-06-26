using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System.Diagnostics.Metrics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AutoKeyboardMacro
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        

        public MainPageViewModel ViewModel { get; private set; } =
        App.Services.GetRequiredService<MainPageViewModel>();


        public MainPage()
        {
            InitializeComponent();

            DataContext = ViewModel;

            this.NavigationCacheMode= NavigationCacheMode.Required;

            var router = App.Services.GetRequiredService<RawInputKeyboardRouter>();
            _ = ViewModel.InitializeAsync(router);

        }
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

        }
     


    }
}
