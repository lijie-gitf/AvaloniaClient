using IM.Application.MessageHandler;
using IM.Core.MessageOperate.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application
{
    public class IMApplicationModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
         
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {

            // 注册MessageHandler，也就是socket处理后的消息
            containerRegistry.RegisterSingleton<IMessageHandler, ChatMessageHandler>();
        }
    }
}
