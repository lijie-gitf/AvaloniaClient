using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IMChat.ChatMessage;

namespace IM.Application.Dto
{
    public class ChatMessageDto : IDisposable
    {
        public MessageOneofCase Type { get; set; }

        public object Content { get; set; }

        public void Dispose()
        {
            if (Content is IDisposable disposable)
                disposable.Dispose();
            Content = null;
        }
    }

    public class TextMessDto
    {
        public string Text { get; set; }
    }

    public class ImageMessDto : BindableBase, IDisposable
    {
        public string? FilePath { get; set; }
        public long FileSize { get; set; }
        private Bitmap? imageSource;

        public string? ActualPath { get; set; }

        public Bitmap? ImageSource
        {
            get => imageSource;
            set => SetProperty(ref imageSource, value);
        }

        private bool failed = false;

        public bool Failed
        {
            get => failed;
            set => SetProperty(ref failed, value);
        }

        public void Dispose()
        {
            imageSource = null;
        }
    }
}
