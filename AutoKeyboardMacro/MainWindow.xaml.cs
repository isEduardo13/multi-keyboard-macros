using AutoKeyboardMacro.Host;
using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.Devices.Enumeration;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AutoKeyboardMacro
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {

        public MainWindow()
        {


            InitializeComponent();
         

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");
           navView.SelectedItem = NavTeclados;
          
            RootFrame.Navigate(typeof(MainPage));
        }
        private void navView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
         
            if (args.IsSettingsSelected)
            {
                RootFrame.Navigate(typeof(MainPage));
                return;
            }

            var selectedItem = args.SelectedItemContainer as NavigationViewItem;
            if (selectedItem != null)
            {
              
                RootFrame.Navigate(typeof(MainPage));
            }
        }


    }
}
