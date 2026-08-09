using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace CoreAffix
{
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isNotNull = value != null;
            if (parameter as string == "Invert" || parameter as string == "Inverse")
            {
                isNotNull = !isNotNull;
            }
            return isNotNull ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? Visibility.Visible : Visibility.Collapsed;
            return value != null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Visibility v && v == Visibility.Visible;
        }
    }

    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? Visibility.Collapsed : Visibility.Visible;
            return value == null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Visibility v && v != Visibility.Visible;
        }
    }

    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return string.IsNullOrEmpty(value as string) ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PriorityColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string prio = value as string ?? "";
            return prio.ToLowerInvariant() switch
            {
                "realtime" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(248, 113, 113)),
                "high" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 146, 60)),
                "abovenormal" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(250, 204, 21)),
                "normal" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(96, 165, 250)),
                "belownormal" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(168, 85, 247)),
                "idle" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(156, 163, 175)),
                _ => new SolidColorBrush(System.Windows.Media.Color.FromRgb(156, 163, 175))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PriorityDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string prio = value as string ?? "";
            return prio.ToLowerInvariant() switch
            {
                "realtime" => "Realtime (Highest system CPU allocation)",
                "high" => "High Priority (Preempts standard apps)",
                "abovenormal" => "Above Normal (Increased CPU cycles)",
                "normal" => "Normal Priority (Standard Windows default)",
                "belownormal" => "Below Normal (Yields CPU to other apps)",
                "idle" => "Idle (Runs only when system is completely idle)",
                _ => prio
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BoolToStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b)
                ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(52, 211, 153))
                : new SolidColorBrush(System.Windows.Media.Color.FromRgb(156, 163, 175));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class AutoSaveStateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b) ? "INSTANT (AUTO-APPLY)" : "MANUAL SAVING";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
