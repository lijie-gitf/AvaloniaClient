using DryIoc.ImTools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Config
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public static  class AppSettings
    {
        private static IConfigurationRoot configuration;
        private static readonly object _lock = new object();
        static AppSettings()
        {
            lock (_lock)
            {
                // 注册配置文件
                configuration = new ConfigurationBuilder()
                   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                   .Build();
                IM_ServerClient = new ServerApiClientAppSettings();
                SocketAppsetting = new SocketAppsetting();
                configuration.GetSection("IM_ServerClient").Bind(IM_ServerClient);
                configuration.GetSection("SocketAppsetting").Bind(SocketAppsetting);
                ChangeToken.OnChange(() => configuration.GetReloadToken(), () =>
                {
                    ReLoad();
                });

            }
 
        }
        public static ServerApiClientAppSettings IM_ServerClient { get; set; }

        public static SocketAppsetting SocketAppsetting { get; set; }
        #region
        private static void ReLoad()//文件改变重新加载文件配置
        {
            configuration.GetSection("IM_ServerClient").Bind(IM_ServerClient);
            configuration.GetSection("SocketAppsetting").Bind(SocketAppsetting);
        }
        #endregion
    }

    /// <summary>
    /// 接口配置
    /// </summary>
    public class ServerApiClientAppSettings
    {
        [ConfigurationKeyName("BaseAddress")]
        public string BaseAddress { get; set; }
     }

    /// <summary>
    /// socket配置
    /// </summary>
    public class SocketAppsetting
    {
        [ConfigurationKeyName("Ip")]
        public string Ip { get; set; }


        [ConfigurationKeyName("Port")]
        public int Port { get; set; }

        [ConfigurationKeyName("AllIdleTime")]
        public int AllIdleTime { get; set; }

        [ConfigurationKeyName("ConnectTime")]
        public int ConnectTime { get; set; }

        [ConfigurationKeyName("ReconnectTime")]
        public int ReconnectTime { get; set; }
    }
}
