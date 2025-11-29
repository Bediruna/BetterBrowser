using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace BetterBrowser.app
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            try
            {
                if (webView != null)
                {
                    await webView.EnsureCoreWebView2Async();
                    webView.NavigationCompleted += WebView_NavigationCompleted;
                    AddressBar.Text = webView.Source?.ToString() ?? string.Empty;
                    UpdateNavButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to initialize WebView2: " + ex.Message, "WebView2 Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void WebView_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                AddressBar.Text = webView.CoreWebView2?.Source ?? webView.Source?.ToString() ?? string.Empty;
                UpdateNavButtons();
            });
        }

        private void UpdateNavButtons()
        {
            BackButton.IsEnabled = webView?.CoreWebView2?.CanGoBack ?? false;
            ForwardButton.IsEnabled = webView?.CoreWebView2?.CanGoForward ?? false;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (webView?.CoreWebView2 != null && webView.CoreWebView2.CanGoBack)
            {
                webView.CoreWebView2.GoBack();
            }
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (webView?.CoreWebView2 != null && webView.CoreWebView2.CanGoForward)
            {
                webView.CoreWebView2.GoForward();
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            webView?.CoreWebView2?.Reload();
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(AddressBar.Text);
        }

        private void AddressBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                NavigateTo(AddressBar.Text);
            }
        }

        private void NavigateTo(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            var uri = text;
            if (!uri.Contains("://"))
            {
                uri = "https://" + uri;
            }

            try
            {
                webView?.CoreWebView2?.Navigate(uri);
            }
            catch
            {
                try
                {
                    webView?.NavigateToString(uri);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Navigation failed: " + ex.Message, "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}