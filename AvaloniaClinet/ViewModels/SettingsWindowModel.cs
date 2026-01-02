using Avalonia;
using AvaloniaClinet.Service;
using ReactiveUI;
using System.Reactive;

namespace AvaloniaClinet.ViewModels
{
    public class SettingsWindowModel : ViewModelBase
    {
        public ReactiveCommand<ViewModelBase, Unit> NavigateTo { get; }

        readonly INavigationService _navigationService;

        /// <summary>
        /// 要显示的页面
        /// </summary>
        private ViewModelBase _currentPgae;
        public ViewModelBase CurrentPage
        {
            get => _currentPgae;

            set => this.RaiseAndSetIfChanged(ref _currentPgae, value);

        }
        /// <summary>
        /// 输入的消息文本
        /// </summary>
        public string _inputText = "头像";
        public string InputText
        {
            get => _inputText;
            set => this.RaiseAndSetIfChanged(ref _inputText, value);
        }
        public SettingsWindowModel(INavigationService navigationService)
        {
            _navigationService= navigationService;
            NavigateTo = ReactiveCommand.Create<ViewModelBase>(x =>
            {

                CurrentPage= _navigationService.NavigateTo(x.GetType());
            });
        }
            

    }
}
