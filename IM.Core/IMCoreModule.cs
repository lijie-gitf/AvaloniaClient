using IM.Core.Client;
using IM.Core.Helper;
using IM.Core.Manager;
using IM.Core.MessageOperate;
using IM.Core.MessageOperate.Handler;
using IM.Core.Processor;
using IM.Core.Processor.Chat;
using IM.Core.Processor.Other;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core
{
    public class IMCoreModule : IModule
    {
        /// <summary>
        /// 模块初始化
        /// </summary>
        /// <param name="containerProvider"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void OnInitialized(IContainerProvider containerProvider)
        {
            //可在这里启动消息队列处理服务以及socket连接
            var server = containerProvider.Resolve<IServer>();
            server.Start();

            // 启动客户端
            var socketClient = containerProvider.Resolve<ISocketClient>();
            socketClient.Start();
        }

        /// <summary>
        /// 相关注入
        /// </summary>
        /// <param name="containerRegistry"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // 注册客户端
            containerRegistry.RegisterSingleton<ISocketClient, Client.SocketClient>();
            //注册soket消息处理器
            containerRegistry.RegisterScoped<IProcessor<FriendChatMessage>, FriendChatMessageProcessor>();
            containerRegistry.RegisterScoped<IProcessor<LoginResponse>, LoginResponseProcessor>();

            // 注册消息分发器
            containerRegistry.RegisterSingleton<ProtobufDispatcher>();
            containerRegistry.RegisterSingleton<IProtobufDispatcher>(d => d.Resolve<ProtobufDispatcher>());
            containerRegistry.RegisterSingleton<IServer>(d => d.Resolve<ProtobufDispatcher>());

            // 注册Helper
            containerRegistry.RegisterSingleton<IMessageHelper, MessageHelper>();

            //注册连接成功事件
            containerRegistry.RegisterSingleton<IConnection, ConnectionManager>();



        }
    }
}
