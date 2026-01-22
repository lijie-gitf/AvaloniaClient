//using Google.Protobuf;
//using IM.Core.Events;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace IM.Core.Processor
//{
//    /// <summary>
//    /// 消息处理基类
//    /// </summary>
//    /// <typeparam name="T"></typeparam>
//    public class ProcessorBase<T> : IProcessor<T>
//    where T : IMessage
//    {
//        protected readonly IContainerProvider _container;
//        public ProcessorBase(IContainerProvider container)
//        {
//            _container = container;
//        }

//        /// <summary>
//        /// 在MessageHelper的队列里获取该方法对消息进行发布
//        /// </summary>
//        /// <param name="message"></param>
//        /// <returns></returns>
//        public async Task Process(T message)
//        {
//            var eventAggregator = _container.Resolve<IEventAggregator>();
//            eventAggregator.GetEvent<ResponseEvent<T>>().Publish(message);
//            await OnProcess(message);
//        }

//        protected virtual Task OnProcess(T message)
//        {
//            return Task.CompletedTask;
//        }
//    }
//}
