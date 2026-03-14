using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AvaloniaClinet;

public partial class ChatInputBoxView : UserControl
{
    #region 依赖属性

    public static readonly StyledProperty<string> MessageTextProperty =
        AvaloniaProperty.Register<ChatInputBoxView, string>(
            nameof(MessageText),
            defaultValue: string.Empty,
                defaultBindingMode: BindingMode.TwoWay);

    public static readonly DirectProperty<ChatInputBoxView, ObservableCollection<AttachmentItemBase>> AttachmentsProperty =
        AvaloniaProperty.RegisterDirect<ChatInputBoxView, ObservableCollection<AttachmentItemBase>>(
            nameof(Attachments),
            o => o._attachments,
            (o, v) => o._attachments = v);

    public static readonly DirectProperty<ChatInputBoxView, bool> HasAttachmentsProperty =
        AvaloniaProperty.RegisterDirect<ChatInputBoxView, bool>(
            nameof(HasAttachments),
            o => o.HasAttachments);

    public static readonly StyledProperty<int> MaxImageSizeProperty =
        AvaloniaProperty.Register<ChatInputBoxView, int>(
            nameof(MaxImageSize),
            defaultValue: 10 * 1024 * 1024); // 10MB

    public static readonly StyledProperty<int> MaxFileSizeProperty =
        AvaloniaProperty.Register<ChatInputBoxView, int>(
            nameof(MaxFileSize),
            defaultValue: 100 * 1024 * 1024); // 100MB

    public static readonly StyledProperty<bool> AllowImagesProperty =
        AvaloniaProperty.Register<ChatInputBoxView, bool>(
            nameof(AllowImages),
            defaultValue: true);

    public static readonly StyledProperty<bool> AllowFilesProperty =
        AvaloniaProperty.Register<ChatInputBoxView, bool>(
            nameof(AllowFiles),
            defaultValue: true);

    public static readonly StyledProperty<bool> EnablePasteSupportProperty =
        AvaloniaProperty.Register<ChatInputBoxView, bool>(
            nameof(EnablePasteSupport),
            defaultValue: true);

    public static readonly StyledProperty<bool> EnableScreenshotSupportProperty =
        AvaloniaProperty.Register<ChatInputBoxView, bool>(
            nameof(EnableScreenshotSupport),
            defaultValue: true);

    #endregion

    #region 私有字段

    private ObservableCollection<AttachmentItemBase> _attachments = new ObservableCollection<AttachmentItemBase>();
    private ItemsControl? _attachmentsControl;
    private TextBox? _messageTextBox;
    private bool _isProcessingPaste = false;

    #endregion

    #region 公共属性

    public string MessageText
    {
        get => GetValue(MessageTextProperty);
        set => SetValue(MessageTextProperty, value);
    }

    public ObservableCollection<AttachmentItemBase> Attachments
    {
        get => _attachments;
        private set => SetAndRaise(AttachmentsProperty, ref _attachments, value);
    }

    public bool HasAttachments => _attachments?.Any() == true;

    public int MaxImageSize
    {
        get => GetValue(MaxImageSizeProperty);
        set => SetValue(MaxImageSizeProperty, value);
    }

    public int MaxFileSize
    {
        get => GetValue(MaxFileSizeProperty);
        set => SetValue(MaxFileSizeProperty, value);
    }

    public bool AllowImages
    {
        get => GetValue(AllowImagesProperty);
        set => SetValue(AllowImagesProperty, value);
    }

    public bool AllowFiles
    {
        get => GetValue(AllowFilesProperty);
        set => SetValue(AllowFilesProperty, value);
    }

    public bool EnablePasteSupport
    {
        get => GetValue(EnablePasteSupportProperty);
        set => SetValue(EnablePasteSupportProperty, value);
    }

    public bool EnableScreenshotSupport
    {
        get => GetValue(EnableScreenshotSupportProperty);
        set => SetValue(EnableScreenshotSupportProperty, value);
    }

    #endregion

    #region 事件

    public event EventHandler<MessageSentEventArgs>? SendClicked;
    public event EventHandler<AttachmentAddedEventArgs>? AttachmentAdded;
    public event EventHandler<AttachmentRemovedEventArgs>? AttachmentRemoved;
    public event EventHandler<AttachmentErrorEventArgs>? AttachmentError;

    #endregion


    #region 构造函数
    public ChatInputBoxView()
    {
        InitializeComponent();
        SetupEventHandlers();
        InitializeAttachmentsControl();
        SetupKeyboardShortcuts();
        CleanupOldTemporaryFiles();

    }
    #endregion

    #region 初始化方法



    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);

    }

    private void SetupEventHandlers()
    {
        _messageTextBox = this.FindControl<TextBox>("MessageTextBox");
        var sendButton = this.FindControl<Button>("SendButton");
        var imageButton = this.FindControl<Button>("ImageButton");
        var fileButton = this.FindControl<Button>("FileButton");
        var screenshotButton = this.FindControl<Button>("ScreenshotButton");
        var emojiButton = this.FindControl<Button>("EmojiButton");
        var moreButton = this.FindControl<Button>("MoreButton");
        var voiceButton = this.FindControl<Button>("VoiceButton");

        if (sendButton != null)
            sendButton.Click += OnSendButtonClick;

        if (imageButton != null)
            imageButton.Click += OnImageButtonClick;

        if (fileButton != null)
            fileButton.Click += OnFileButtonClick;

        if (screenshotButton != null)
            screenshotButton.Click += OnScreenshotButtonClick;

        if (_messageTextBox != null)
        {
            // 双向绑定MessageText
            _messageTextBox.GetObservable(TextBox.TextProperty)
                .Subscribe(text => MessageText = text);

            // 监听文本框的粘贴事件
            _messageTextBox.AddHandler(
                InputElement.PointerReleasedEvent,
                OnTextBoxPointerReleased,
                RoutingStrategies.Tunnel);

            // 监听拖放事件
            _messageTextBox.AddHandler(
                DragDrop.DropEvent,
                OnDrop);

            _messageTextBox.AddHandler(
                DragDrop.DragOverEvent,
                OnDragOver);
        }

        // 其他按钮事件
        if (emojiButton != null)
            emojiButton.Click += OnEmojiButtonClick;

        if (moreButton != null)
            moreButton.Click += OnMoreButtonClick;

        if (voiceButton != null)
            voiceButton.Click += OnVoiceButtonClick;
    }

    private void InitializeAttachmentsControl()
    {
        _attachmentsControl = this.FindControl<ItemsControl>("AttachmentsControl");
        if (_attachmentsControl != null)
        {
            _attachmentsControl.ItemsSource = _attachments;
        }

        // 监听附件集合变化
        _attachments.CollectionChanged += (s, e) =>
        {
            RaisePropertyChanged(HasAttachmentsProperty, !HasAttachments, HasAttachments);
            Dispatcher.UIThread.Post(() =>
            {
                _attachmentsControl.ItemsSource = null; // 先清空
                _attachmentsControl.ItemsSource = _attachments; // 重新赋值
            });
            // 更新ItemsControl的Items
            //if (_attachmentsControl != null)
            //{
            //    _attachmentsControl.ItemsSource=null; // 先清空
            //    _attachmentsControl.ItemsSource = _attachments; // 重新赋值
            //}
        };
    }

    private void SetupKeyboardShortcuts()
    {
        // 全局快捷键监听
        this.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);

        if (_messageTextBox != null)
        {
            _messageTextBox.KeyUp += OnTextBoxKeyUp;
            _messageTextBox.KeyDown += OnMessageTextBoxKeyDown;
        }
    }

    #endregion
    #region 事件处理方法

    private async void OnTextBoxPointerReleased(object? sender, Avalonia.Input.PointerReleasedEventArgs e)
    {
        Console.WriteLine("黏贴");
        // 检查是否是右键点击，然后处理粘贴
        if (e.InitialPressMouseButton == Avalonia.Input.MouseButton.Right && _messageTextBox != null)
        {
            // 可以在这里显示右键菜单
            await ShowContextMenu(e);
        }
    }

    private async void OnImageButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!AllowImages)
            return;

        await SelectAndAddImages();
    }

    private async void OnFileButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!AllowFiles)
            return;

        await SelectAndAddFiles();
    }

    private async void OnScreenshotButtonClick(object? sender, RoutedEventArgs e)
    {
        if (!AllowImages || !EnableScreenshotSupport)
            return;

        await ShowScreenshotInstructions();
    }

    private void OnEmojiButtonClick(object? sender, RoutedEventArgs e)
    {
        ShowEmojiPicker();
    }

    private void OnMoreButtonClick(object? sender, RoutedEventArgs e)
    {
        ShowMoreOptionsMenu();
    }

    private void OnVoiceButtonClick(object? sender, RoutedEventArgs e)
    {
        StartVoiceInput();
    }

    private void OnSendButtonClick(object? sender, RoutedEventArgs e)
    {
        SendMessage();
    }
    private void OnTextBoxKeyUp(object sender, KeyEventArgs e)
    {
        // 检查是否释放了Ctrl键和V键，此时执行粘贴操作。
        if (e.Key == Key.V && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            // 执行粘贴操作，例如调用TextBox的Paste方法。
            // 但通常Avalonia的TextBox控件会自动处理Ctrl+V的粘贴操作，不需要额外调用Paste方法。
            // 如果你需要自定义粘贴行为，可以在这里实现。
            // 例如：你可以在这里阻止默认的粘贴行为，然后执行一些自定义逻辑后再手动插入文本。
            e.Handled = true; // 阻止默认的粘贴行为（如果你不希望默认粘贴发生）
        }
    }
    private void OnMessageTextBoxKeyDown(object? sender, KeyEventArgs e)
    {

        // 处理 Ctrl+V 粘贴
        if (e.Key == Key.V && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            HandlePasteFromClipboard();
            e.Handled = true;
            return;
        }

        // 其他按键处理
        if (e.Key == Key.Enter)
        {
            if (e.KeyModifiers == KeyModifiers.None)
            {
                SendMessage();
                e.Handled = true;
            }
            else if (e.KeyModifiers == KeyModifiers.Control)
            {
                InsertNewLine();
                e.Handled = true;
            }
        }
    }

    private async void OnKeyDown(object? sender, KeyEventArgs e)
    {
        // 处理全局快捷键
        if (e.Key == Key.D && e.KeyModifiers == KeyModifiers.Control)
        {
            ClearAll();
            e.Handled = true;
        }
        else if (e.Key == Key.A && e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Alt))
        {
            if (EnableScreenshotSupport)
            {
                await ShowScreenshotInstructions();
                e.Handled = true;
            }
        }
        else if (e.Key == Key.V && e.KeyModifiers == (KeyModifiers.Control))
        {
            if (e.Source is TextBox)
            {
                var textBox = (TextBox)e.Source;
                if (textBox == _messageTextBox)
                {
                    HandlePasteFromClipboard();
                    e.Handled = true;
                    return;
                }
            }
        }
    }

    #endregion
    #region 粘贴处理方法

    private async void HandlePasteFromClipboard()
    {
        if (!EnablePasteSupport || _isProcessingPaste || _messageTextBox == null)
            return;

        _isProcessingPaste = true;

        try
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null)
                return;

            var clipboard = topLevel.Clipboard;
            if (clipboard == null)
                return;

            // 获取剪贴板中的格式
            var formats = await clipboard.GetDataFormatsAsync();
            if (formats == null || !formats.Any())
                return;

            bool handled = false;

            // 1. 优先检查是否有文件
            if (formats.Contains(DataFormat.File))
            {
                var files = await clipboard.TryGetFilesAsync();
                if (files != null && files.Any())
                {
                    await ProcessClipboardFiles(files);
                    handled = true;
                }
            }

            // 2. 检查是否有图片数据
            if (!handled)
            {
                handled = await TryProcessClipboardImage(formats);
            }

            // 3. 如果是纯文本，让默认粘贴行为继续
            if (!handled && formats.Contains(DataFormat.Text))
            {
                // 让文本框正常粘贴文本
                _messageTextBox.Paste();
                handled = true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"粘贴处理失败: {ex.Message}");
            OnAttachmentError("粘贴失败", ex);
        }
        finally
        {
            _isProcessingPaste = false;
        }
    }

    #endregion
    #region 拖放处理方法

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        // 允许拖放文件
        if (e.DataTransfer.Contains(DataFormat.File))
        {
            e.DragEffects = DragDropEffects.Copy;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }

        e.Handled = true;
    }

    private async void OnDrop(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.Contains(DataFormat.File))
        {
            var files = e.DataTransfer.TryGetFiles();
            if (files != null)
            {
                await ProcessDroppedFiles(files);
            }
        }

        e.Handled = true;
    }

    private async Task ProcessDroppedFiles(IEnumerable<IStorageItem?>? items)
    {
        if (items == null)
            return;

        foreach (var item in items)
        {
            if (item is IStorageFile file)
            {
                await ProcessSingleFile(file);
            }
        }
    }

    #endregion

    #region 文件选择方法

    private async Task SelectAndAddImages()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
            return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择图片",
            AllowMultiple = true,
            FileTypeFilter = new[]
            {
                    new FilePickerFileType("图片文件")
                    {
                        Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.gif", "*.bmp", "*.webp", "*.tiff" },
                        MimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp", "image/tiff" }
                    }
                }
        });

        if (files != null && files.Any())
        {
            await ProcessImageFiles(files);
        }
    }

    private async Task SelectAndAddFiles()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
            return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择文件",
            AllowMultiple = true,
            FileTypeFilter = new[]
            {
                    new FilePickerFileType("所有文件") { Patterns = new[] { "*" } }
                }
        });

        if (files != null && files.Any())
        {
            await ProcessFileFiles(files);
        }
    }

    #endregion
    #region 剪贴板处理方法

    private async Task ProcessClipboardFiles(IReadOnlyList<IStorageItem> items)
    {
        foreach (var item in items)
        {
            if (item is IStorageFile file)
            {
                await ProcessSingleFile(file);
            }
        }
    }

    private async Task<bool> TryProcessClipboardImage(IReadOnlyList<DataFormat> formats)
    {
        try
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel?.Clipboard == null)
                return false;

            // 尝试获取图片
            var image = await topLevel.Clipboard.TryGetBitmapAsync();
            if (image != null)
            {
                await CreateAttachmentFromImage(image, $"screenshot_{DateTime.Now:yyyyMMddHHmmss}.png");
                return true;
            }

            // 尝试获取文件
            var files = await topLevel.Clipboard.TryGetFilesAsync();
            if (files != null && files.Any())
            {
                // 检查是否是图片文件
                foreach (var file in files)
                {
                    var extension = Path.GetExtension(file.Name).ToLowerInvariant();
                    if (IsImageExtension(extension))
                    {
                        if (file is IStorageFile storageFile)
                        {
                            await ProcessSingleFile(storageFile);
                        }

                        return true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"处理剪贴板图片失败: {ex.Message}");
            OnAttachmentError("处理剪贴板图片失败", ex);
        }

        return false;
    }

    private async Task ProcessSingleFile(IStorageFile file)
    {
        try
        {
            var fileInfo = await file.GetBasicPropertiesAsync();
            var fileName = file.Name;
            var filePath = file.Path.LocalPath;
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            // 检查文件大小
            if (IsImageExtension(extension))
            {
                if (fileInfo.Size > (ulong)MaxImageSize)
                {
                    await ShowErrorAsync($"图片文件大小超过限制 ({MaxImageSize / 1024 / 1024}MB)");
                    return;
                }

                await CreateImageAttachment(file, filePath, fileName, fileInfo.Size.GetValueOrDefault());
            }
            else
            {
                if (fileInfo.Size > (ulong)MaxFileSize)
                {
                    await ShowErrorAsync($"文件大小超过限制 ({MaxFileSize / 1024 / 1024}MB)");
                    return;
                }

                await CreateFileAttachment(filePath, fileName, fileInfo.Size.GetValueOrDefault());
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"处理文件失败: {ex.Message}");
            OnAttachmentError($"处理文件失败: {file.Name}", ex);
        }
    }

    #endregion
    #region 附件创建方法

    private async Task ProcessImageFiles(IReadOnlyList<IStorageFile> files)
    {
        foreach (var file in files)
        {
            await ProcessSingleFile(file);
        }
    }

    private async Task ProcessFileFiles(IReadOnlyList<IStorageFile> files)
    {
        foreach (var file in files)
        {
            await ProcessSingleFile(file);
        }
    }

    private async Task CreateImageAttachment(IStorageFile file, string filePath, string fileName, ulong fileSize)
    {
        var attachment = new ImageAttachmentItem
        {
            Id = Guid.NewGuid().ToString(),
            FilePath = filePath,
            FileName = fileName,
            FileSize = (long)fileSize,
            Type = AttachmentType.Image,
            Uploaded = false,
            IsTemporaryFile = false,
            CreatedTime = DateTime.Now
        };
 
        // 尝试创建缩略图
        try
        {
            await using var stream = await file.OpenReadAsync();
            attachment.Thumbnail = new Bitmap(stream);
            if (attachment.Thumbnail.PixelSize.Width < attachment.Thumbnail.PixelSize.Height)
            {
                attachment.Width = 50;
                attachment.Height = double.NaN;
            }
            else
            {
                attachment.Height = 50;
                attachment.Width = double.NaN;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"创建缩略图失败: {ex.Message}");
            // 继续添加附件，没有缩略图
        }

        AddAttachment(attachment);
    }

    private async Task CreateFileAttachment(string filePath, string fileName, ulong fileSize)
    {
        var attachment = new FileAttachmentItem
        {
            Id = Guid.NewGuid().ToString(),
            FilePath = filePath,
            FileName = fileName,
            FileSize = (long)fileSize,
            Type = GetAttachmentType(fileName),
            Uploaded = false,
            IsTemporaryFile = false,
            CreatedTime = DateTime.Now
        };

        AddAttachment(attachment);
    }

    private async Task CreateAttachmentFromImage(IImage image, string fileName)
    {
        try
        {
            // 将图片保存到临时文件
            var tempDir = Path.Combine(Path.GetTempPath(), "ChatAttachments");
            Directory.CreateDirectory(tempDir);

            var tempFilePath = Path.Combine(tempDir, fileName);

            if (image is Bitmap bitmap)
            {
                // 保存图片
                bitmap.Save(tempFilePath);

                var fileInfo = new FileInfo(tempFilePath);

                if (fileInfo.Length > MaxImageSize)
                {
                    await ShowErrorAsync($"图片大小超过限制 ({MaxImageSize / 1024 / 1024}MB)");
                    try { File.Delete(tempFilePath); } catch { }
                    return;
                }

                var attachment = new ImageAttachmentItem
                {
                    Id = Guid.NewGuid().ToString(),
                    FilePath = tempFilePath,
                    FileName = fileName,
                    FileSize = fileInfo.Length,
                    Thumbnail = bitmap,
                    Type = AttachmentType.Image,
                    Uploaded = false,
                    IsTemporaryFile = true,
                    CreatedTime = DateTime.Now
                };
                if (attachment.Thumbnail.PixelSize.Width < attachment.Thumbnail.PixelSize.Height)
                {
                    attachment.Width = 50;
                    attachment.Height = double.NaN;
                }
                else
                {
                    attachment.Height = 50;
                    attachment.Width = double.NaN;
                }
                AddAttachment(attachment);

                // 在文本框中添加提示
                if (_messageTextBox != null && string.IsNullOrWhiteSpace(_messageTextBox.Text))
                {
                    _messageTextBox.Text = "[图片]";
                }
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"保存图片失败: {ex.Message}");
            OnAttachmentError("保存截图失败", ex);
        }
    }

    private async Task CreateAttachmentFromStream(Stream stream, string fileName, string mimeType)
    {
        try
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "ChatAttachments");
            Directory.CreateDirectory(tempDir);

            var tempFilePath = Path.Combine(tempDir, fileName);

            await using (var fileStream = File.Create(tempFilePath))
            {
                await stream.CopyToAsync(fileStream);
            }

            var fileInfo = new FileInfo(tempFilePath);

            if (fileInfo.Length > MaxImageSize)
            {
                await ShowErrorAsync($"图片大小超过限制 ({MaxImageSize / 1024 / 1024}MB)");
                try { File.Delete(tempFilePath); } catch { }
                return;
            }

            // 创建缩略图
            Bitmap? thumbnail = null;
            try
            {
                stream.Position = 0;
                thumbnail = new Bitmap(stream);
            }
            catch
            {
                // 如果无法创建缩略图，忽略
            }

            var attachment = new ImageAttachmentItem
            {
                Id = Guid.NewGuid().ToString(),
                FilePath = tempFilePath,
                FileName = fileName,
                FileSize = fileInfo.Length,
                Thumbnail = thumbnail,
                Type = AttachmentType.Image,
                Uploaded = false,
                IsTemporaryFile = true,
                CreatedTime = DateTime.Now
            };

            AddAttachment(attachment);

            if (_messageTextBox != null && string.IsNullOrWhiteSpace(_messageTextBox.Text))
            {
                _messageTextBox.Text = "[图片]";
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"处理图片流失败: {ex.Message}");
            OnAttachmentError("处理图片数据失败", ex);
        }
    }

    #endregion

    #region 核心方法

    public void AddAttachment(AttachmentItemBase attachment)
    {
        Dispatcher.UIThread.Post(() =>
        {
            _attachments.Add(attachment);
            AttachmentAdded?.Invoke(this, new AttachmentAddedEventArgs(attachment));
        });
    }

    public bool RemoveAttachment(string attachmentId)
    {
        var attachment = _attachments.FirstOrDefault(a => a.Id == attachmentId);
        if (attachment != null)
        {
            // 如果是临时文件，删除文件
            if (attachment.IsTemporaryFile && File.Exists(attachment.FilePath))
            {
                try
                {
                    File.Delete(attachment.FilePath);
                }
                catch
                {
                    // 忽略删除失败
                }
            }

            _attachments.Remove(attachment);
            AttachmentRemoved?.Invoke(this, new AttachmentRemovedEventArgs(attachmentId));
            return true;
        }
        return false;
    }

    public void ClearAttachments()
    {
        var attachmentsToRemove = _attachments.ToList();
        _attachments.Clear();

        // 删除所有临时文件
        foreach (var attachment in attachmentsToRemove)
        {
            if (attachment.IsTemporaryFile && File.Exists(attachment.FilePath))
            {
                try
                {
                    File.Delete(attachment.FilePath);
                }
                catch
                {
                    // 忽略删除失败
                }
            }

            AttachmentRemoved?.Invoke(this, new AttachmentRemovedEventArgs(attachment.Id));
        }
    }

    public void ClearMessage()
    {
        MessageText = string.Empty;
    }

    public void ClearAll()
    {
        ClearMessage();
        ClearAttachments();
    }

    public void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(MessageText) && !HasAttachments)
            return;

        var eventArgs = new MessageSentEventArgs
        {
            Message = MessageText,
            Attachments = new List<AttachmentItemBase>(_attachments)
        };

        SendClicked?.Invoke(this, eventArgs);

        // 发送后清空，但保留临时文件直到用户确认发送成功
        // ClearAll(); // 不在这里清空，由调用者决定
    }

    private void InsertNewLine()
    {
        if (_messageTextBox == null)
            return;

        var caretIndex = _messageTextBox.CaretIndex;
        var text = _messageTextBox.Text;

        if (caretIndex >= 0 && caretIndex <= text.Length)
        {
            _messageTextBox.Text = text.Insert(caretIndex, Environment.NewLine);
            _messageTextBox.CaretIndex = caretIndex + Environment.NewLine.Length;
        }
    }

    #endregion
    #region 工具方法

    private bool IsImageExtension(string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" or ".tiff" or ".tif" => true,
            _ => false
        };
    }

    private AttachmentType GetAttachmentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" or ".tiff" or ".tif" => AttachmentType.Image,
            ".pdf" => AttachmentType.PDF,
            ".doc" or ".docx" => AttachmentType.Word,
            ".xls" or ".xlsx" or ".csv" => AttachmentType.Excel,
            ".ppt" or ".pptx" => AttachmentType.PowerPoint,
            ".zip" or ".rar" or ".7z" or ".tar" or ".gz" => AttachmentType.Archive,
            ".txt" or ".log" or ".md" => AttachmentType.Text,
            ".mp3" or ".wav" or ".flac" or ".aac" or ".ogg" or ".m4a" => AttachmentType.Audio,
            ".mp4" or ".avi" or ".mov" or ".mkv" or ".wmv" or ".flv" or ".m4v" => AttachmentType.Video,
            _ => AttachmentType.File
        };
    }

    #endregion

    #region UI交互方法

    private async Task ShowContextMenu(Avalonia.Input.PointerReleasedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window && _messageTextBox != null)
        {
            var contextMenu = new ContextMenu
            {
                Items =
                    {
                        new MenuItem
                        {
                            Header = "粘贴",
                            Command = new RelayCommand(async () => await HandlePasteFromClipboardAsync())
                        },
                        new Separator(),
                        new MenuItem
                        {
                            Header = "清空",
                            Command = new RelayCommand(ClearAll)
                        }
                    }
            };

            contextMenu.Open(_messageTextBox);
        }
    }

    private async Task HandlePasteFromClipboardAsync()
    {
        if (_messageTextBox != null)
        {
            _messageTextBox.Focus();
            await Task.Delay(50); // 给焦点一点时间
            HandlePasteFromClipboard();
        }
    }

    private async Task ShowScreenshotInstructions()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            Window dialog = null!;
            var closeButton = new Button
            {
                Content = "知道了",
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Thickness(0, 20, 0, 0),
                Width = 100
            };
            closeButton.Click += (s, e) => dialog.Close();
            dialog = new Window
            {
                Title = "截图提示",
                Width = 400,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 10,
                    Children =
                        {
                            new TextBlock
                            {
                                Text = "截图使用方法:",
                                FontSize = 16,
                                FontWeight = FontWeight.Bold
                            },
                            new TextBlock
                            {
                                Text = "1. 使用系统截图工具（如Win+Shift+S）截取屏幕",
                                Margin = new Thickness(0, 10, 0, 0)
                            },
                            new TextBlock
                            {
                                Text = "2. 回到聊天窗口，在输入框按 Ctrl+V 粘贴截图"
                            },
                            new TextBlock
                            {
                                Text = "3. 或者直接将截图文件拖拽到输入框"
                            },
                           closeButton
                        }
                }
            };

            await dialog.ShowDialog(window);
        }
    }

    private void ShowEmojiPicker()
    {
        // TODO: 实现表情选择器
        Console.WriteLine("打开表情选择器");
    }

    private void ShowMoreOptionsMenu()
    {
        // TODO: 实现更多选项菜单
        Console.WriteLine("打开更多选项菜单");
    }

    private void StartVoiceInput()
    {
        // TODO: 实现语音输入
        Console.WriteLine("开始语音输入");
    }

    private async Task ShowErrorAsync(string message)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        { // 先声明 dialog 变量
            Window dialog = null!;
            var closeButton = new Button
            {
                Content = "确定",
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Width = 80
            };

            closeButton.Click += (s, e) => dialog.Close();
            dialog = new Window
            {
                Title = "错误",
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 20,
                    Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap
                    },
                    closeButton
                }
                }
            };

            await dialog.ShowDialog(window);
        }
    }

    private void OnAttachmentError(string message, Exception? exception = null)
    {
        AttachmentError?.Invoke(this, new AttachmentErrorEventArgs(message, exception));
    }

    #endregion
    #region 清理方法

    private void CleanupOldTemporaryFiles()
    {
        try
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "ChatAttachments");
            if (!Directory.Exists(tempDir))
                return;

            var files = Directory.GetFiles(tempDir);
            foreach (var file in files)
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    // 删除超过24小时的临时文件
                    if (fileInfo.CreationTime < DateTime.Now.AddDays(-1))
                    {
                        File.Delete(file);
                    }
                }
                catch
                {
                    // 忽略删除失败的文件
                }
            }
        }
        catch
        {
            // 忽略清理过程中的错误
        }
    }

    public void CleanupTemporaryFiles()
    {
        try
        {
            var tempAttachments = _attachments
                .Where(a => a.IsTemporaryFile)
                .ToList();

            foreach (var attachment in tempAttachments)
            {
                try
                {
                    if (File.Exists(attachment.FilePath))
                    {
                        File.Delete(attachment.FilePath);
                    }
                }
                catch
                {
                    // 忽略删除失败
                }
            }

            // 同时清理旧的临时文件目录
            CleanupOldTemporaryFiles();
        }
        catch
        {
            // 忽略错误
        }
    }

    private void Border_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _messageTextBox.Focus();
    }


    #endregion
}