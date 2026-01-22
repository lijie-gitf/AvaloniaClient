using Avalonia.Controls.Notifications;
using DryIoc;
using Google.Protobuf;
using IM.Core.Client;
using IM.Core.Events;
using IM.Core.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Helper
{
    public class MessageHelper: IMessageHelper
    {
        private readonly ISocketClient client;
        private readonly IEventAggregator eventAggregator;

        public MessageHelper(ISocketClient client, IEventAggregator eventAggregator)
        {
            this.client = client;
            this.eventAggregator = eventAggregator;

        }

        public async Task<bool> SendMessage(ImPacket request)
        {
            if (!client.IsConnected || client.Channel == null)
            {
                // eventAggregator.GetEvent<NotificationEvent>().Publish(new NotificationEventArgs
                // {
                //     Message = "未连接到服务器，请检查网络连接或服务器状态。",
                //     Type = NotificationType.Error
                // });
                return false;
            }

            try
            {
                await client.Channel.WriteAndFlushAsync(request);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 发送消息，并获取相应消息T类型必须要为服务端相应的消息类型，在消息处理器处理后发布事件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task<T?> SendMessageWithResponse<T>(ImPacket request) where T : IMessage
        {
            DateTime startTime = DateTime.Now;
            // 1. 创建 TaskCompletionSource
            TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();

            // 2. 订阅响应事件（只关心这一次的响应）
            IDisposable token = null;
             token = eventAggregator.GetEvent<ResponseEvent<T>>().Subscribe(e =>
            {
                if (!taskCompletionSource.Task.IsCompleted)
                    taskCompletionSource.SetResult(e);
                    token?.Dispose();//完成后立即取消订阅
            });

            if (!client.IsConnected || client.Channel == null)
                return default;

            try
            {
                //3、 发送消息
                await client.Channel.WriteAndFlushAsync(request);

                // 4. 等待响应（异步挂起）
                Task wait = Task.Delay(TimeSpan.FromSeconds(8));
                var task = await Task.WhenAny(taskCompletionSource.Task, wait);
                token?.Dispose();


                if (task == taskCompletionSource.Task)
                    return taskCompletionSource.Task.Result;
                else
                {
                    taskCompletionSource.SetCanceled();
                    eventAggregator.GetEvent<NotificationEvent>().Publish(new NotificationEventArgs
                    {
                        Message = "消息处理超时，请检查网络连接或服务器状态。",
                        Type = NotificationType.Error
                    });
                    return default;
                }
            }
            catch
            {
                //5、取消订阅，避免内存泄漏
                token?.Dispose();
                return default;
            }
            finally
            {
                DateTime endTime = DateTime.Now;
              
            }
        }

        public async Task<T?> SendMessageWithResponse<T>(ImPacket request, TimeSpan MaxTime,
            CancellationTokenSource? cancellationTokenSource = null) where T : IMessage
        {
            TaskCompletionSource<T> taskCompletionSource =
                new TaskCompletionSource<T>(cancellationTokenSource?.Token ?? CancellationToken.None);
            var token = eventAggregator.GetEvent<ResponseEvent<T>>().Subscribe(e =>
            {
                if (!taskCompletionSource.Task.IsCompleted)
                    taskCompletionSource.SetResult(e);
            });

            if (!client.IsConnected || client.Channel == null)
            {
                // eventAggregator.GetEvent<NotificationEvent>().Publish(new NotificationEventArgs
                // {
                //     Message = "未连接到服务器，请检查网络连接或服务器状态。",
                //     Type = NotificationType.Error
                // });
                return default;
            }

            try
            {
                // 发送消息
                await client.Channel.WriteAndFlushAsync(request);

                Task wait = Task.Delay(MaxTime);
                var task = await Task.WhenAny(taskCompletionSource.Task, wait);
                token?.Dispose();


                if (task == taskCompletionSource.Task)
                {
                    return taskCompletionSource.Task.Result;
                }
                else
                {
                    taskCompletionSource.SetCanceled();
                    eventAggregator.GetEvent<NotificationEvent>().Publish(new NotificationEventArgs
                    {
                        Message = "消息处理超时，请检查网络连接或服务器状态。",
                        Type = NotificationType.Error
                    });
                    return default;
                }
            }
            catch
            {
                token?.Dispose();
                return default;
            }
        }
    }
}
