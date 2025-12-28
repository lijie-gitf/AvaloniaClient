using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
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
        if (DataContext is AttachmentItem attachment)
        {
            // ≤È’“∏∏º∂ChatInputBox
            var parent = this.FindAncestorOfType<ChatInputBoxView>();
            if (parent != null)
            {
                parent.RemoveAttachment(attachment.Id);
            }
        }
    }
}