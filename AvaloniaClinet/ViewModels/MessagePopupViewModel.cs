using DynamicData;
using IMChat;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class MessagePopupViewModel : ViewModelBase
    {   

        /// <summary>
        /// 托盘列表
        /// </summary>

        private ObservableCollection<MessagePopupModel> _message = new ObservableCollection<MessagePopupModel>();


        public ObservableCollection<MessagePopupModel> Messages
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }



    }
}
