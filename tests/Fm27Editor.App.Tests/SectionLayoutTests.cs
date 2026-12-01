using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace Fm27Editor.App.Tests;

public sealed class SectionLayoutTests
{
    [Fact]
    public void A_child_save_marks_and_clears_pending_edits()
    {
        AvaloniaTestThread.Run(() =>
        {
            var save = new Button { Content = "Save changes", IsVisible = false, IsEnabled = false };
            var rail = new ContentControl();
            var body = SectionHost.Build("section-save-test",
                [new SectionHost.Section("Contract", "Contract", new StackPanel { Children = { save } })],
                "Contract", null, rail);
            var window = new Window { Content = new StackPanel { Children = { rail, body } } };
            window.Show();
            try
            {
                var list = rail.GetLogicalDescendants().OfType<ListBox>().Single();
                save.IsEnabled = true;
                Assert.Equal("Contract *", list.Items[0]!.ToString());
                save.IsEnabled = false;
                Assert.Equal("Contract", list.Items[0]!.ToString());
            }
            finally { window.Close(); }
        });
    }

    [Theory]
    [InlineData(700)]
    [InlineData(1000)]
    public void Long_contract_labels_fit_their_column_without_losing_text(double width)
    {
        AvaloniaTestThread.Run(() =>
        {
            var form = new UiKit.TwoColumnFormBuilder()
                .AddRow(0, "Minimum Fee Release Clause", new TextBox())
                .AddRow(1, "Wage After Reaching International Caps", new TextBox());
            var grid = form.Grid;
            grid.Measure(new Size(width, double.PositiveInfinity));
            grid.Arrange(new Rect(0, 0, width, grid.DesiredSize.Height));
            foreach (var label in grid.Children.OfType<TextBlock>())
            {
                var full = new TextBlock { Text = label.Text, FontSize = label.FontSize,
                    FontFamily = label.FontFamily, TextWrapping = TextWrapping.Wrap };
                full.Measure(new Size(label.Bounds.Width, double.PositiveInfinity));
                Assert.True(label.Bounds.Height >= full.DesiredSize.Height - 1,
                    $"'{label.Text}' needs {full.DesiredSize.Height}px but has {label.Bounds.Height}px");
                Assert.True(label.Bounds.Width <= 160, "Label must stay in its own column");
            }
        });
    }
}
