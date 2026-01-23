using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using System;

namespace AvaloniaClinet.Service
{
    public interface INavigationService : IDisposable
    {

        ViewModelBase NavigateTo<T>() where T : ViewModelBase;

        ViewModelBase NavigateTo(Type type);
    }

    public class NavigationService : INavigationService
    {


        private readonly IContainerProvider _serviceProvider;

        public NavigationService(IContainerProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void Dispose()
        {
            Console.WriteLine("释放");
        }

        public ViewModelBase NavigateTo<T>() where T : ViewModelBase
        {
            var name = typeof(T).Name;
            var viewModel = _serviceProvider.Resolve<T>();
            return viewModel;
        }

        public ViewModelBase NavigateTo(Type type) 
        {
            var viewModel = _serviceProvider.Resolve(type);
            return viewModel as ViewModelBase;
        }
    }
}
