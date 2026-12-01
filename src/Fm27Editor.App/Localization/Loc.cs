using System.Globalization;
using Avalonia;
using Avalonia.Controls;
namespace Fm27Editor.App;

public static class Loc
{
    public static CultureInfo FormatCulture => CultureInfo.InvariantCulture;

    public static string S(string english) => Shortcuts.Label(english);

    public static string F(string englishTemplate, params object?[] args)
        => string.Format(FormatCulture, S(englishTemplate), args);

    public static T Bind<T>(T control, Action apply) where T : Visual
    {
        apply();
        return control;
    }

    public static TextBlock BindText(TextBlock tb, string key) => Bind(tb, () => tb.Text = S(key));
    public static Button BindContent(Button btn, string key) => Bind(btn, () => btn.Content = S(key));
    public static T BindTip<T>(T ctl, string key) where T : Control => Bind(ctl, () =>
    {
        ToolTip.SetTip(ctl, S(key));
        Avalonia.Automation.AutomationProperties.SetName(ctl, S(key));
    });
    public static T BindToolTip<T>(T ctl, string key) where T : Control => BindTip(ctl, key);
    public static TextBox BindWatermark(TextBox tb, string key) => Bind(tb, () => tb.Watermark = S(key));
}
