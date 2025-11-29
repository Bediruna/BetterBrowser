using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using BetterBrowser.app.ViewModels;

namespace BetterBrowser.app
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;
        private TabViewModel? _currentTabSubscription;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new MainViewModel();
            DataContext = _vm;
            _vm.PropertyChanged += Vm_PropertyChanged;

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

                    if (_vm.SelectedTab != null)
                    {
                        webView.Source = new Uri(_vm.SelectedTab.Address);
                        SubscribeToSelectedTab(_vm.SelectedTab);
                    }

                    AddressBar.Text = webView.Source?.ToString() ?? string.Empty;
                    UpdateNavButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to initialize WebView2: " + ex.Message, "WebView2 Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.SelectedTab))
            {
                var sel = _vm.SelectedTab;
                SubscribeToSelectedTab(sel);
                if (sel != null && webView?.CoreWebView2 != null)
                {
                    try
                    {
                        webView.CoreWebView2.Navigate(sel.Address);
                    }
                    catch
                    {
                        // fallback
                        webView.Source = new Uri(sel.Address);
                    }
                }
            }
        }

        private void SubscribeToSelectedTab(TabViewModel? tab)
        {
            if (_currentTabSubscription != null)
            {
                _currentTabSubscription.PropertyChanged -= SelectedTab_PropertyChanged;
            }

            _currentTabSubscription = tab;

            if (_currentTabSubscription != null)
            {
                _currentTabSubscription.PropertyChanged += SelectedTab_PropertyChanged;
            }
        }

        private void SelectedTab_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TabViewModel.Address))
            {
                var tab = sender as TabViewModel;
                if (tab != null && webView?.CoreWebView2 != null)
                {
                    try
                    {
                        webView.CoreWebView2.Navigate(tab.Address);
                    }
                    catch
                    {
                        webView.Source = new Uri(tab.Address);
                    }
                }
            }
        }

        private void WebView_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                AddressBar.Text = webView.CoreWebView2?.Source ?? webView.Source?.ToString() ?? string.Empty;
                if (_vm.SelectedTab != null)
                {
                    _vm.SelectedTab.Address = AddressBar.Text;
                }

                UpdateNavButtons();
            });
        }

        private void UpdateNavButtons()
        {
            _vm.CanGoBack = webView?.CoreWebView2?.CanGoBack ?? false;
            _vm.CanGoForward = webView?.CoreWebView2?.CanGoForward ?? false;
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

            var uriStr = text;
            if (!uriStr.Contains("://"))
            {
                uriStr = "https://" + uriStr;
            }

            try
            {
                webView?.CoreWebView2?.Navigate(uriStr);
            }
            catch
            {
                try
                {
                    webView?.NavigateToString(uriStr);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Navigation failed: " + ex.Message, "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}