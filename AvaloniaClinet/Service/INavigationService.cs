using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Service
{
    public interface INavigationService
    {
        public ContentControl _contentHost { get; set; }
        void NavigateTo<T>() where T : UserControl;
        void NavigateTo(UserControl page);
    }

    public class NavigationService : INavigationService
    {
        public ContentControl _contentHost { get; set; }

        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _contentHost= new ContentControl();
        }

        public void NavigateTo<T>() where T : UserControl
        {

            var control = _serviceProvider.GetRequiredService<T>();
            var page = Activator.CreateInstance<T>();
            _contentHost.Content = page;


        }

        public void NavigateTo(UserControl page)
        {
        
            _contentHost.Content = page;
        }
    }
}
