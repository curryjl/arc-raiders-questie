using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace QuestTracker
{
    public partial class QuestGuideWindow : Window
    {
        private bool isInitialized = false;
        private CoreWebView2Environment? environment;
        private Task? initializationTask;

        public QuestGuideWindow()
        {
            InitializeComponent();
            this.Loaded += QuestGuideWindow_Loaded;
        }

        private async void QuestGuideWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await EnsureInitializedAsync();
        }

        private async Task EnsureInitializedAsync()
        {
            if (isInitialized)
                return;

            // If initialization is already in progress, wait for it
            if (initializationTask != null)
            {
                await initializationTask;
                return;
            }

            initializationTask = InitializeWebViewAsync();
            await initializationTask;
        }

        private async Task InitializeWebViewAsync()
        {
            try
            {
                // Set up WebView2 environment with custom user data folder
                var userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "QuestTracker",
                    "WebView2"
                );

                // Ensure the directory exists
                Directory.CreateDirectory(userDataFolder);

                environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await GuideWebView.EnsureCoreWebView2Async(environment);
                isInitialized = true;
                Console.WriteLine("Quest Guide WebView2 initialized successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing Quest Guide WebView2: {ex.Message}");
                System.Windows.MessageBox.Show($"Failed to initialize browser: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async void LoadUrl(string url)
        {
            await EnsureInitializedAsync();

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                GuideWebView.Source = uri;
                Console.WriteLine($"Loading URL in separate window: {url}");
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                this.Close();
            }
        }
    }
}
