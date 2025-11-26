using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace XmindToExcelTool.Converters
{
    /// <summary>
    /// 加载状态到前景色转换器
    /// </summary>
    public class LoadingToForegroundConverter : IValueConverter
    {
        public static readonly LoadingToForegroundConverter Default = new LoadingToForegroundConverter();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isLoading)
            {
                return isLoading ? Brushes.Orange : Brushes.Black;
            }
            
            return Brushes.Black;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}