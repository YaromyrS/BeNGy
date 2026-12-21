using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Brush = Microsoft.UI.Xaml.Media.Brush;
using SolidColorBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;
using Style = Microsoft.UI.Xaml.Style;
using Thickness = Microsoft.UI.Xaml.Thickness;

namespace BeNGy.Platforms.Windows;

/// <summary>
/// A line in the language picker between the system's languages and the
/// others. WinUI's ComboBox has no separator item, so the first of the others
/// gets a top border, the line, with a little room above it. The items stay as
/// they are: selection, the keyboard and screen readers work as before.
/// </summary>
public static class LanguagePickerGroups
{
    /// <param name="box">The picker's ComboBox.</param>
    /// <param name="firstOther">What the picker shows for the first of the other languages.</param>
    public static void Attach(ComboBox box, string firstOther)
    {
        var selector = new LineAbove(box, firstOther);
        box.ItemContainerStyleSelector = selector;
        box.ActualThemeChanged += (_, _) => selector.Repaint();
    }

    private sealed class LineAbove(ComboBox box, string firstOther) : StyleSelector
    {
        private ComboBoxItem? _marked;

        // Called whenever a container is prepared for an item, including a
        // recycled one, so a container that no longer holds that item is reset.
        protected override Style SelectStyleCore(object item, DependencyObject container)
        {
            if (container is ComboBoxItem c)
            {
                if (item?.ToString() == firstOther)
                {
                    c.Margin = new Thickness(0, 3, 0, 0);
                    c.Padding = new Thickness(11, 8, 11, 7);
                    c.BorderThickness = new Thickness(0, 1, 0, 0);
                    c.BorderBrush = LineBrush();
                    _marked = c;
                }
                else
                {
                    c.ClearValue(FrameworkElement.MarginProperty);
                    c.ClearValue(Control.PaddingProperty);
                    c.ClearValue(Control.BorderThicknessProperty);
                    c.ClearValue(Control.BorderBrushProperty);
                    if (ReferenceEquals(c, _marked)) _marked = null;
                }
            }
            return null!; // the default ComboBoxItem style
        }

        public void Repaint()
        {
            if (_marked is not null) _marked.BorderBrush = LineBrush();
        }

        // The colors of Windows' own menu separators (DividerStrokeColorDefault).
        // The picker may follow BeNGy's theme rather than the app's, so the
        // color comes from the picker's actual theme, not a theme resource.
        private Brush LineBrush()
        {
            if (new global::Windows.UI.ViewManagement.AccessibilitySettings().HighContrast)
                return box.Foreground;
            return new SolidColorBrush(box.ActualTheme == ElementTheme.Dark
                ? Microsoft.UI.ColorHelper.FromArgb(0x15, 0xFF, 0xFF, 0xFF)
                : Microsoft.UI.ColorHelper.FromArgb(0x0F, 0x00, 0x00, 0x00));
        }
    }
}
