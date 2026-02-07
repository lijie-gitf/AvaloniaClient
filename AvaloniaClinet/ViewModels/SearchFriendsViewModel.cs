using Avalonia.Controls;
using Prism.Navigation.Regions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class SearchFriendsViewModel : ViewModelBase
    {

        private string _text="搜索好友页面";
        public string Text
        {
            get => _text;
            set => this.RaiseAndSetIfChanged(ref _text, value);

        }
    }
}
