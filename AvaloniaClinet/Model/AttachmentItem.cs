using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class AttachmentItem
    {
        public string Id { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public AttachmentType Type { get; set; }
        public Bitmap? Thumbnail { get; set; }
        public bool Uploaded { get; set; }
        public string? UploadedUrl { get; set; }
        public string? UploadProgress { get; set; }

        public bool IsTemporaryFile { get; set; }
        public DateTime CreatedTime { get; set; } = DateTime.Now;
    }

    public class AttachmentAddedEventArgs : EventArgs
    {
        public AttachmentItem Attachment { get; }

        public AttachmentAddedEventArgs(AttachmentItem attachment)
        {
            Attachment = attachment;
        }
    }

    public class AttachmentRemovedEventArgs : EventArgs
    {
        public string AttachmentId { get; }

        public AttachmentRemovedEventArgs(string attachmentId)
        {
            AttachmentId = attachmentId;
        }
    }
    public class AttachmentErrorEventArgs : EventArgs
    {
        public string Message { get; }
        public Exception? Exception { get; }

        public AttachmentErrorEventArgs(string message, Exception? exception = null)
        {
            Message = message;
            Exception = exception;
        }
    }
    public class MessageSentEventArgs : EventArgs
    {
        public string Message { get; set; } = string.Empty;
        public List<AttachmentItem> Attachments { get; set; } = new List<AttachmentItem>();
    }
}
