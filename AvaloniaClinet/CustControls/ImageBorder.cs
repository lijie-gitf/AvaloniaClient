using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.CustControls
{
    public class ImageBorder:Border
    {
        public static readonly StyledProperty<string> NormalImagePathProperty =
       AvaloniaProperty.Register<ImageBorder, string>(nameof(NormalImagePath), "");

        public static readonly StyledProperty<string> SelectedImagePathProperty =
            AvaloniaProperty.Register<ImageBorder, string>(nameof(SelectedImagePath), "");

        public static readonly StyledProperty<bool> IsSelectedProperty =
            AvaloniaProperty.Register<ImageBorder, bool>(nameof(IsSelected));

        public static readonly StyledProperty<int> ImageWidthProperty =
            AvaloniaProperty.Register<ImageBorder, int>(nameof(ImageWidth), 30);

        public static readonly StyledProperty<int> ImageHeightProperty =
        AvaloniaProperty.Register<ImageBorder, int>(nameof(ImageHeight), 30);

        public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<ImageBorder, string>(nameof(Text), "");

        public static readonly StyledProperty<bool> IsShwoTextProperty =
     AvaloniaProperty.Register<ImageBorder, bool>(nameof(IsShwoText), false);

        public static readonly StyledProperty<string> TitleProperty =
     AvaloniaProperty.Register<ImageBorder, string>(nameof(IsShwoText), "", defaultBindingMode: BindingMode.TwoWay);

        public string Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }
        public bool IsShwoText
        {
            get => GetValue(IsShwoTextProperty);
            set => SetValue(IsShwoTextProperty, value);
        }
        public string Text
        {
            get => GetValue(TextProperty);
            set=> SetValue(TextProperty, value);
        }
        public int ImageWidth
        {
            get => GetValue(ImageWidthProperty);
            set => SetValue(ImageWidthProperty, value);
        }

        public int ImageHeight
        {
            get => GetValue(ImageHeightProperty);
            set => SetValue(ImageHeightProperty, value);
        }
        public string NormalImagePath
        {
            get => GetValue(NormalImagePathProperty);
            set => SetValue(NormalImagePathProperty, value);
        }

        public string SelectedImagePath
        {
            get => GetValue(SelectedImagePathProperty);
            set => SetValue(SelectedImagePathProperty, value);
        }

        public bool IsSelected
        {
            get => GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        private Image _internalImage;

        private TextBlock _textBolock;
        private TextBlock _titleBolock;
        private readonly Panel _contentPanel;
        private Border _border;
        public ImageBorder()
        {
            // 创建内部Image
            _internalImage = new Image
            {
                Stretch = Stretch.Uniform
            };
            _contentPanel = new Panel();
            _titleBolock = new TextBlock()
            {
                FontSize= 12,
                Margin=new Thickness(0,2,0,0),
                Foreground= Brushes.White,
                HorizontalAlignment=Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment=Avalonia.Layout.VerticalAlignment.Bottom
            };
            _internalImage.Width = ImageHeight;
            _internalImage.Height = ImageWidth;
            _internalImage.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
            _contentPanel.Children.Add(_internalImage);
            _contentPanel.Children.Add(_titleBolock);
            Child = _contentPanel;

            // 监听属性变化
            IsSelectedProperty.Changed.AddClassHandler<ImageBorder>((x, e) => x.UpdateImage());
            NormalImagePathProperty.Changed.AddClassHandler<ImageBorder>((x, e) => x.UpdateImage());
            SelectedImagePathProperty.Changed.AddClassHandler<ImageBorder>((x, e) => x.UpdateImage());
           
            IsShwoTextProperty.Changed.AddClassHandler<ImageBorder>((x, e) => x.UpdateBorder());
            TitleProperty.Changed.AddClassHandler<ImageBorder>((x, e) => { 
                x._titleBolock.Text = Title;
            });
            // 点击选中
            //Tapped += (s, e) => {
            //    Console.WriteLine("点击");
            //};

            // 初始化
            UpdateImage();
        }

        private void UpdateImage()
        {
            if (string.IsNullOrEmpty(SelectedImagePath) || string.IsNullOrEmpty(NormalImagePath))
            {
                return;
            }

            _internalImage.Source = IsSelected
                ? new Bitmap(AssetLoader.Open(new Uri(SelectedImagePath)))
                : new Bitmap(AssetLoader.Open(new Uri(NormalImagePath)));
        }

    
   
        private void UpdateBorder()
        {
            _contentPanel.Children.Clear();
            // 创建内部Image
            _internalImage = new Image
            {
                Stretch = Stretch.Uniform,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };

            _textBolock = new TextBlock()
            {
                Foreground = Brushes.White,
                FontSize = 12,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            _border = new Border()
            {
                CornerRadius = new CornerRadius(30, 30, 30, 30),
                Background = Brushes.Red,
                Width = 25,
                Height = 15,
                Margin = new Thickness(0, -3, 0, 0),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
            };
            _titleBolock = new TextBlock()
            {
                FontSize = 12,
                Margin = new Thickness(0, 2, 0, 0),
                Foreground = Brushes.White,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom
            };
            _border.Child = _textBolock;
            _textBolock.Text = Text;

            _internalImage.Width = ImageHeight;
            _internalImage.Height = ImageWidth;
            _contentPanel.Children.Add(_internalImage);
            _contentPanel.Children.Add(_border);
            _contentPanel.Children.Add(_titleBolock);
            Child = _contentPanel;
            // 将_textBolock的Text属性绑定到依赖属性Text
            _textBolock.Bind(TextBlock.TextProperty, new Binding(nameof(Text))
            {
                Source=this,Mode=BindingMode.TwoWay
            });
            //TextProperty.Changed.AddClassHandler<ImageBorder>((x, e) => x.UpdateText());
        }
    }
}
