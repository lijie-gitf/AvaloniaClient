using Avalonia.Controls;
using Avalonia.Controls.Templates;
using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using System;

namespace AvaloniaClinet
{
    /// <summary>
    /// 制模板的匹配和构建逻辑,通过model对应视图
    /// </summary>
    public class ViewLocator : IDataTemplate
    {
        public Control? Build(object? param)
        {
            if (param is null)
                return null;

            var viewModelType = param.GetType();

            // var viewTypeName = viewModelType.FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
            var viewType = MapViewModel.GetView(viewModelType.FullName);//这里不通过命名约定获取，改为自定义的映射获取
     
            if (viewType != null)
            {
                // Try to get the view from the DI container
                var view = App.Current.Container.Resolve(viewType) as Control;
                if (view != null)
                {
                    if (viewType == typeof(ChatControlView))
                    {
                        var userChatControlView = App.Current.Container.Resolve<UserChatControlView>();
                        userChatControlView.SetChatView(view);
                    }
                    return view;
                }

                // Fallback to creating a new instance if the view is not registered
                //return ActivatorUtilities.CreateInstance(App.ServiceProvider, viewType)!;

                return App.Current.Container.Resolve(viewType) as Control;
            }

            return new TextBlock { Text = "Not Found: " + viewModelType.Name };
        }

        public bool Match(object? data)
        {
            return data is ViewModelBase;
        }
    }
}
