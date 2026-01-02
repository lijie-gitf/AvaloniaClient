using Avalonia;
using AvaloniaClinet.Service;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Linq;
using System.Security.AccessControl;

namespace AvaloniaClinet.ViewModels
{
    public class PageState
    {
        /// <summary>
        /// 是否选择
        /// </summary>
        public bool IsAccountStoragePage { get; set; }
        public bool IsGeneralPage { get; set; }
    }
    public class SettingsWindowModel : ViewModelBase
    {
        public ReactiveCommand<ViewModelBase, Unit> NavigateTo { get; }

        readonly INavigationService _navigationService;


        /// <summary>
        /// 计算属性，页面选择
        /// </summary>

        private readonly ObservableAsPropertyHelper<PageState> _pageState;
        public PageState PageState => _pageState.Value;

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
            NavigateTo = ReactiveCommand.Create<ViewModelBase>(x =>
            {

                CurrentPage = _navigationService.NavigateTo(x.GetType());
            });
            this.WhenAnyValue(x => x.CurrentPage)
          .Select(pageType => new PageState()
          {
              IsAccountStoragePage = pageType is AccountStorageViewModel,
              IsGeneralPage = pageType is Page1Model
          })
          .ToProperty(this, x => x.PageState, out _pageState);

        }


    }
}
