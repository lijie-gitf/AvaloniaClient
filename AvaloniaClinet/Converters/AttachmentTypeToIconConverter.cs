using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class AttachmentTypeToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is AttachmentType type)
            {
                return type switch
                {
                    AttachmentType.Image => "avares://YourNamespace/Assets/Icons/attachment_image.png",
                    AttachmentType.PDF => "avares://YourNamespace/Assets/Icons/attachment_pdf.png",
                    AttachmentType.Word => "avares://YourNamespace/Assets/Icons/attachment_word.png",
                    AttachmentType.Excel => "avares://YourNamespace/Assets/Icons/attachment_excel.png",
                    AttachmentType.PowerPoint => "avares://YourNamespace/Assets/Icons/attachment_ppt.png",
                    AttachmentType.Audio => "avares://YourNamespace/Assets/Icons/attachment_audio.png",
                    AttachmentType.Video => "avares://YourNamespace/Assets/Icons/attachment_video.png",
                    AttachmentType.Archive => "avares://YourNamespace/Assets/Icons/attachment_archive.png",
                    _ => "avares://YourNamespace/Assets/Icons/attachment_file.png"
                };
            }
            return "avares://YourNamespace/Assets/Icons/attachment_file.png";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
