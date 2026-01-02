using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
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


        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void Dispose()
        {
            Console.WriteLine("释放");
        }

        public ViewModelBase NavigateTo<T>() where T : ViewModelBase
        {
            var viewModel = _serviceProvider.GetRequiredService<T>();
            return viewModel;
        }

        public ViewModelBase NavigateTo(Type type) 
        {
            var viewModel = _serviceProvider.GetRequiredService(type);
            return viewModel as ViewModelBase;
        }
    }
}
