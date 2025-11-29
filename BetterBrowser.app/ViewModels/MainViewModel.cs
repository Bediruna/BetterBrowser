using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BetterBrowser.app.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TabViewModel> Tabs { get; } = new ObservableCollection<TabViewModel>();

        private TabViewModel? _selectedTab;
        public TabViewModel? SelectedTab
        {
            get => _selectedTab;
            set { _selectedTab = value; OnPropertyChanged(); }
        }

        public ICommand NewTabCommand { get; }
        public ICommand CloseTabCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        public ICommand BackCommand { get; }
        public ICommand ForwardCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand GoCommand { get; }

        private bool _canGoBack;
        public bool CanGoBack { get => _canGoBack; set { _canGoBack = value; OnPropertyChanged(); } }

        private bool _canGoForward;
        public bool CanGoForward { get => _canGoForward; set { _canGoForward = value; OnPropertyChanged(); } }

        public MainViewModel()
        {
            NewTabCommand = new RelayCommand(_ => AddTab());
            CloseTabCommand = new RelayCommand(p => CloseTab(p as TabViewModel));
            OpenSettingsCommand = new RelayCommand(_ => OpenSettings());

            BackCommand = new RelayCommand(_ => { }, _ => CanGoBack);
            ForwardCommand = new RelayCommand(_ => { }, _ => CanGoForward);
            RefreshCommand = new RelayCommand(_ => { });
            GoCommand = new RelayCommand(p => { /* navigation triggered from view */ });

            // default tab
            AddTab();
        }

        private void AddTab()
        {
            var t = new TabViewModel { Title = "New Tab", Address = "https://www.bing.com" };
            Tabs.Add(t);
            SelectedTab = t;
        }

        private void CloseTab(TabViewModel? tab)
        {
            if (tab == null) return;
            var idx = Tabs.IndexOf(tab);
            Tabs.Remove(tab);
            if (Tabs.Count == 0)
            {
                AddTab();
                return;
            }

            SelectedTab = Tabs[Math.Max(0, idx - 1)];
        }

        private void OpenSettings()
        {
            // noop for now; View will handle showing settings
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}