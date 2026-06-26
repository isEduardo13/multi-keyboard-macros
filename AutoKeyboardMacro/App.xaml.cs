using AutoKeyboardMacro.data;
using AutoKeyboardMacro.Host;
using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.repository;
using AutoKeyboardMacro.Services;
using AutoKeyboardMacro.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AutoKeyboardMacro
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// The main application window. Use <c>App.Window</c> from any class that needs
        /// the window reference (for dialogs, pickers, interop, etc.).
        /// </summary>
        public static Window Window { get; private set; } = null!;

        /// <summary>
        /// The UI thread dispatcher. Use <c>App.DispatcherQueue</c> to marshal calls
        /// to the UI thread. Fully qualified to avoid CS0104 ambiguity with
        /// <see cref="Windows.System.DispatcherQueue"/>.
        /// </summary>
        public static Microsoft.UI.Dispatching.DispatcherQueue DispatcherQueue { get; private set; } = null!;

        /// <summary>
        /// The native window handle (HWND). Use for file pickers,
        /// <c>DataTransferManager</c>, and any WinRT interop that requires
        /// <c>InitializeWithWindow</c>.
        /// </summary>
        public static nint WindowHandle =>
            WinRT.Interop.WindowNative.GetWindowHandle(Window);


        public static IServiceProvider Services { get; private set; } = null!;

        /// <summary>
        /// Initializes the singleton application object.
        /// </summary>
        public App()
        {
            InitializeComponent();

            var services = new ServiceCollection();
            services.AddSingleton<LiteDbContext>();
            services.AddSingleton(provider =>
            {
                var context = provider.GetRequiredService<LiteDbContext>();

                return context.Database;
            });
            services.AddSingleton<DatabaseInitializer>();

            services.AddSingleton<IKeyboardRepository, KeyboardRepository>();
            services.AddSingleton<IKeyboardDetectionService, KeyboardDetectionService>();
            services.AddSingleton<KeyboardService>();
            services.AddSingleton<IHotkeyService, HotkeyService>();
            services.AddSingleton<RawInputKeyboardRouter>();
            services.AddSingleton<RuntimeService>();    
            services.AddTransient<MainPageViewModel>();
            
           
            services.AddSingleton<AppRuntimeHost>();
           

            Services = services.BuildServiceProvider();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            Window = new MainWindow();
            var initializer = Services.GetRequiredService<DatabaseInitializer>();
            var sync = Services.GetRequiredService<KeyboardService>();
            var runtime = Services.GetRequiredService<RuntimeService>();
            var host = Services.GetRequiredService<AppRuntimeHost>();
            

            initializer.Initialize();
            await sync.SyncAsync(); 
            runtime.Start();
            host.Start(Window);
            
            DispatcherQueue = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
           
            Window.Activate();
           
        }
    }
}
