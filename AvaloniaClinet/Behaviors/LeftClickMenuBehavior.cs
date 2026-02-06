// LeftClickMenuBehavior.cs
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Xaml.Interactivity;
using AvaloniaClinet.Model;
using System.Collections.ObjectModel;

namespace AvaloniaClinet.Behaviors
{
    /// <summary>
    /// 自定义菜单
    /// </summary>
    public class LeftClickMenuBehavior : Behavior<Control>
    {
        public static readonly StyledProperty<ObservableCollection<MenuData>> MenuItemsSourceProperty =
            AvaloniaProperty.Register<LeftClickMenuBehavior, ObservableCollection<MenuData>>(
                nameof(MenuItemsSource));

        public static readonly StyledProperty<PlacementMode> PlacementProperty =
            AvaloniaProperty.Register<LeftClickMenuBehavior, PlacementMode>(
                nameof(Placement), defaultValue: PlacementMode.Bottom);

        public static readonly StyledProperty<double> VerticalOffsetProperty =
            AvaloniaProperty.Register<LeftClickMenuBehavior, double>(
                nameof(VerticalOffset), defaultValue: 0.0);

        public ObservableCollection<MenuData> MenuItemsSource
        {
            get => GetValue(MenuItemsSourceProperty);
            set => SetValue(MenuItemsSourceProperty, value);
        }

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

        private MenuFlyout _flyout = new();
        public LeftClickMenuBehavior()
        {
            MenuItemsSource = new ObservableCollection<MenuData>();
        }
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.PointerPressed += OnPointerPressed;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PointerPressed -= OnPointerPressed;
            _flyout.Hide(); // 安全隐藏
            base.OnDetaching();
        }

        private void OnPointerPressed(object sender, PointerPressedEventArgs e)
        {
            var point = e.GetCurrentPoint(AssociatedObject);
            if (!point.Properties.IsLeftButtonPressed) return;

            // 每次点击都重建 MenuItem，确保无 Parent 冲突
            _flyout.Items.Clear();

            if (MenuItemsSource is { Count: > 0 })
            {
                foreach (var data in MenuItemsSource)
                {
                    var menuItem = CreateMenuItem(data);
                    _flyout.Items.Add(menuItem);
                }
            }

            _flyout.Placement = Placement;
            _flyout.VerticalOffset = VerticalOffset;
            _flyout.ShowAt(AssociatedObject);
        }

        private MenuItem CreateMenuItem(MenuData data)
        {
            var menuItem = new MenuItem
            {
                Header = data.Header,
                Icon = data.Icon,
                Command = data.Command,
                CommandParameter = data.CommandParameter,
                IsEnabled = data.IsEnabled,
                Tag=data 
            };
            if (data.Command == null)
            {
                menuItem.Click += data.Click;

            }

            // 递归处理子菜单
            if (data.Children is { Count: > 0 })
            {
                foreach (var child in data.Children)
                {
                    menuItem.Items.Add(CreateMenuItem(child));
                }
            }

            return menuItem;
        }
    }
}