using Avalonia;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using Prism.Ioc;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Linq;
using System.Security.AccessControl;

namespace AvaloniaClinet.ViewModels
{

    public class SettingsWindowModel : ViewModelBase
    {

        public ReactiveCommand<ViewModelBase, Unit> NavigateTo { get; }

        readonly INavigationService _navigationService;


        /// <summary>
        /// 计算属性，页面选择
        /// </summary>

        private readonly ObservableAsPropertyHelper<SettingsPageState> _pageState;
        public SettingsPageState PageState => _pageState.Value;

        /// <summary>
        /// 要显示的页面
        /// </summary>
        private ViewModelBase _currentPgae;
        public ViewModelBase CurrentPage
        {
            get => _currentPgae;

            set => this.RaiseAndSetIfChanged(ref _currentPgae, value);

        }

        public SettingsWindowModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            CurrentPage = App.Current.Container.Resolve<AccountStorageViewModel>();
            NavigateTo = ReactiveCommand.Create<ViewModelBase>(x =>
            {

                CurrentPage = _navigationService.NavigateTo(x.GetType());
            });
            this.WhenAnyValue(x => x.CurrentPage)
          .Select(pageType => new SettingsPageState()
          {
              IsAccountStoragePage = pageType is AccountStorageViewModel,
              IsGeneralPage = pageType is Page1Model
          })
          .ToProperty(this, x => x.PageState, out _pageState);

        }


    }
}
