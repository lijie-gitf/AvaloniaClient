using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AvaloniaClinet;

public partial class AttachmentPreView : UserControl
{
    private Button? _removeButton;
    public AttachmentPreView()
    {
        InitializeComponent();
        _removeButton = this.FindControl<Button>("RemoveButton");
        if (_removeButton != null)
        {
            _removeButton.Click += OnRemoveButtonClick;
        }
    }

    private void OnRemoveButtonClick(object? sender, RoutedEventArgs e)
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