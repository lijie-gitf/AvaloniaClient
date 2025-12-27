using AvaloniaClinet.Service;
using ReactiveUI;
using System.Reactive;

namespace AvaloniaClinet.ViewModels
{
    public class MainWindowModel : ViewModelBase
    {
        /// <summary>
        /// 要显示的页面
        /// </summary>
        private ViewModelBase _currentPgae;
        public ViewModelBase CurrentPage
        {
            get => _currentPgae;

            set => this.RaiseAndSetIfChanged(ref _currentPgae, value);

        }


    }
}
