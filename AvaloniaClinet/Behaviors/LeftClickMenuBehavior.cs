using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Xaml.Interactivity;
using System.Collections.ObjectModel;

namespace AvaloniaClinet.Behaviors
{
    public class LeftClickMenuBehavior : Behavior<Control>
    {
        public static readonly StyledProperty<ObservableCollection<MenuItem>> MenuItemsProperty =
            AvaloniaProperty.Register<LeftClickMenuBehavior, ObservableCollection<MenuItem>>(
                nameof(MenuItems));


        public static readonly StyledProperty<PlacementMode> PlacementProperty =
          AvaloniaProperty.Register<LeftClickMenuBehavior, PlacementMode>(
              nameof(Placement));

        public static readonly StyledProperty<double> VerticalOffsetProperty=
               AvaloniaProperty.Register<LeftClickMenuBehavior, double>(
              nameof(VerticalOffset));
        public ObservableCollection<MenuItem> MenuItems
        {
            get => GetValue(MenuItemsProperty);
            set => SetValue(MenuItemsProperty, value);
        }


        /// <summary>
        /// 弹出框位置
        /// </summary>
        public PlacementMode Placement
        {
            get => GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        public double VerticalOffset
        {
            get => GetValue(VerticalOffsetProperty);
            set => SetValue(VerticalOffsetProperty, value);
        }

        private MenuFlyout _flyout;

        public LeftClickMenuBehavior()
        {
            MenuItems = new ObservableCollection<MenuItem>();
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            _flyout = new MenuFlyout();
            UpdateFlyoutItems();

            AssociatedObject.PointerPressed += OnPointerPressed;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PointerPressed -= OnPointerPressed;
            base.OnDetaching();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == MenuItemsProperty)
            {
                UpdateFlyoutItems();
            }
            base.OnPropertyChanged(change);
        }

        private void UpdateFlyoutItems()
        {
            _flyout?.Items.Clear();
            if (MenuItems != null)
            {
                foreach (var item in MenuItems)
                {
                    // 创建新的MenuItem实例，而不是直接添加
                    var newItem = CreateMenuItem(item);
                    _flyout.Items.Add(newItem);
                }
            }
        }

        private MenuItem CreateMenuItem(MenuItem sourceItem)
        {
            var menuItem = new MenuItem
            {
                Header = sourceItem.Header,
                // 复制可见属性
                Icon = sourceItem.Icon,
                IsEnabled = sourceItem.IsEnabled,
                // 复制其他需要的属性...
                Tag = sourceItem // 保存源引用，便于后续处理
            };

            // 关键：同时处理 Command 和 Click
            if (sourceItem.Command != null)
            {
                // 1. 复制Command（如果源MenuItem有Command）
                menuItem.Command = sourceItem.Command;
                menuItem.CommandParameter = sourceItem.CommandParameter;
            }
            else
            {
                // 2. 如果没有Command但有Click事件，复制Click事件
                // 注意：这里不能直接赋值，需要订阅事件
                menuItem.Click += (s, e) =>
                {
                    // 手动触发源MenuItem的Click事件
                    sourceItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                };
            }

            // 3. 复制InputGesture（快捷键）
            menuItem.InputGesture = sourceItem.InputGesture;

            // 递归复制子菜单项
            if (sourceItem.Items != null && sourceItem.Items.Count > 0)
            {
                foreach (var child in sourceItem.Items)
                {
                    if (child is MenuItem childMenuItem)
                    {
                        menuItem.Items.Add(CreateMenuItem(childMenuItem));
                    }
                }
            }

            return menuItem;
        }

        private void OnPointerPressed(object sender, PointerPressedEventArgs e)
        {
      
            var point = e.GetCurrentPoint(AssociatedObject);

            if (point.Properties.IsLeftButtonPressed)
            {
                _flyout.Placement =Placement;

                _flyout.VerticalOffset =VerticalOffset;
                _flyout.ShowAt(AssociatedObject);
                // e.Handled = true; // 谨慎使用
            }
        }
    }
}