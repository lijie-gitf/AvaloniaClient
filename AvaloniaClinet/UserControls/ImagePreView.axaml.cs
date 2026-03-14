using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AvaloniaClinet;

public partial class ImagePreView : UserControl
{
    private Button? _removeButton;
    public ImagePreView()
    {
        InitializeComponent();
   
    }

 

    private void Border_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        if (DataContext is AttachmentItemBase attachment)
        {
            // 查找父级ChatInputBox
            var parent = this.FindAncestorOfType<ChatInputBoxView>();
            if (parent != null)
            {
                parent.RemoveAttachment(attachment.Id);
            }
        }
    }
}