using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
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
                    _flyout.Items.Add(item);
                }
            }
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