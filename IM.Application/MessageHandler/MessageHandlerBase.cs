using Google.Protobuf;
using IM.Application.IManager;
using IM.Core.MessageOperate.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.MessageHandler
{
    public delegate Task MessageEvent<T>(IScopedProvider scopedProvider, T message);
    public abstract class MessageHandlerBase : IMessageHandler
    {
        protected readonly IContainerProvider _containerProvider;
        protected readonly IUserManager _userManager;

        protected readonly List<SubscriptionToken> _subscriptionTokens = new();

        public MessageHandlerBase(IContainerProvider containerProvider)
        {
            _containerProvider = containerProvider;
            _userManager = _containerProvider.Resolve<IUserManager>();
        }

      

        protected abstract void OnRegisterEvent(IEventAggregator eventAggregator);

        protected async void ExecuteInScope<T>(T value, MessageEvent<T> action) where T : IMessage
        {
            using var scope = _containerProvider.CreateScope();
            await action(scope, value);
        }

        public void RegisterEvent(IEventAggregator eventAggregator)
           => OnRegisterEvent(eventAggregator);

        public void UnRegisterEvent(IEventAggregator eventAggregator)
        {

            foreach (var token in _subscriptionTokens)
                token.Dispose();
            _subscriptionTokens.Clear();
        }
    }
}
