using DotNetty.Codecs;
using DotNetty.Handlers.Timeout;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using DotNetty.Transport.Channels.Sockets;
using Example;
using IM.Core.Config;
using IM.Core.Events;
using IM.Core.Protobuf;
using IM.Core.Srver.Handler;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Client
{
    /// <summary>
    /// socket客户端
    /// </summary>
    public class SocketClient : ISocketClient
    {

        private MultithreadEventLoopGroup? group;
        private Bootstrap? bootstrap;

        /// <summary>
        /// 是否连接
        /// </summary>
        private bool isConnected;

        public bool IsConnected
        {
            get => isConnected;
            private set
            {
                Console.WriteLine(value);
                isConnected = value;
                if (value)
                    reconnectCount = 0;
                eventAggregator.GetEvent<ConnectEvent>().Publish(value);
            }
        }
        private readonly (int, int, int) reconnectConfig;

        private readonly List<Type>? channels;//socket的处理管道

        private int reconnectCount = 0;

        public IChannel? Channel { get; private set; }

        private IContainerProvider _containerProvider;
        private readonly IEventAggregator eventAggregator;

        public SocketClient(IContainerProvider containerProvider)
        {
            _containerProvider= containerProvider;
            eventAggregator = _containerProvider.Resolve<IEventAggregator>()!;
            // 初始化客户端处理器
 
            channels = new SocketClientBuilder().HandlerInit().GetChannels();
            reconnectConfig = GetReconnect();
        }

        /// <summary>
        /// 服务器启动
        /// </summary>
        protected virtual async Task ClientConnectAsync()
        {
         
            // 设置环境变量,不记录已发字节流
            Environment.SetEnvironmentVariable("io.netty.allocator.numDirectArenas", "0");
            Environment.SetEnvironmentVariable("io.netty.allocator.numHeapArenas", "0");

            group ??= new MultithreadEventLoopGroup();

            if (bootstrap == null)
            {
                bootstrap = new Bootstrap();
                bootstrap
                    .Group(group)
                    .Channel<TcpSocketChannel>()
                    .Option(ChannelOption.TcpNodelay, true)
                    .Option(ChannelOption.ConnectTimeout, TimeSpan.FromSeconds(reconnectConfig.Item1))
                    .Handler(new ActionChannelInitializer<ISocketChannel>(channel =>
                    {
                        IChannelPipeline pipeline = channel.Pipeline;
                        // 2. 自定义解码器：将字节流解析为ImPacket对象
                        pipeline.AddLast("packetDecoder", new ImPacketDecoder());

                        // ========== 出站流程 (编码) ==========
                        // 1. 自定义编码器：将ImPacket对象编码为字节流
                        pipeline.AddLast("packetEncoder", new ImPacketEncoder());
                        pipeline.AddLast(new IdleStateHandler(0, 0, reconnectConfig.Item3));//读空闲，写空闲，全空闲

                        if (channels == null) return;
                        foreach (var type in channels)
                        {
                            var handle = (IChannelHandler)_containerProvider.Resolve(type)!;
                            pipeline.AddLast(handle);
                        }
                    }));
                bootstrap.RemoteAddress(GetAddress());
            }

            // 尝试连接服务器
            try
            {
                IChannel channel = await bootstrap!.ConnectAsync();
                if (channel.Open || channel.Active)
                {
                    Channel = channel;
                    _ = Channel.CloseCompletion.ContinueWith((t, s) => { scheduleReconnect(); }, this,
                        TaskContinuationOptions.ExecuteSynchronously);
                    IsConnected = true;
                }
                else
                {
                    scheduleReconnect();
                }
            }
            catch (Exception ex)
            {
                scheduleReconnect();
            }
        }

        private void scheduleReconnect()
        {
            if (Channel != null && Channel.Active) return;

            reconnectCount++;
            if (group != null)
                group.Schedule(async () => await ClientConnectAsync(), TimeSpan.FromSeconds(reconnectConfig.Item2));
        }
        public async Task ChangeAddress()
        {
            await Stop();
            bootstrap?.RemoteAddress(GetAddress());
            await ClientConnectAsync();
        }
       
        public async Task Start() => await ClientConnectAsync();
   

        public async Task Stop()
        {
            IsConnected = false;

            if (Channel is { Active: true })
                await Channel.CloseAsync();
            Channel = null;
        }
        #region Congiuration

        /// <summary>
        /// 获取配置服务器地址，测试写死，后续些配置文件
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        private IPEndPoint GetAddress()
        {
            string ip = AppSettings.SocketAppsetting.Ip; //服务器ip
            int port = AppSettings.SocketAppsetting.Port;//端口
            return new IPEndPoint(IPAddress.Parse(ip), port);
        }

        /// <summary>
        /// 获取重连配置
        /// </summary>
        /// <returns></returns>
        private (int, int, int) GetReconnect()
        {
            int connectTime = AppSettings.SocketAppsetting.ConnectTime; 
            int reconnectTime = AppSettings.SocketAppsetting.ReconnectTime; 
            int allIdleTime = AppSettings.SocketAppsetting.AllIdleTime;//心跳检查间隔时间 
            return (connectTime, reconnectTime, allIdleTime);
        }

        #endregion
    }
}
