using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BetterBrowser.app.ViewModels
{
    public class TabViewModel : INotifyPropertyChanged
    {
        private string _title = "New Tab";
        private string _address = "https://www.bing.com";

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(); }
        }

        public override string ToString() => Title;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}