using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace Beutl.Extensions.PsdTachie.Editors;

internal static class EditorLayout
{
    // What the element panel lays its fields out in. The host does not tell an extension where its editor is shown.
    private const string FieldsPanelTypeName = "Beutl.Editor.Components.PropertyEditors.Views.PropertyFieldsPanel";

    /// <summary>
    /// Lays out a property header above its editor, as Beutl does where <paramref name="editor"/> is shown. In the
    /// element panel it is a heading that opens and closes the editor, which lies on the bare panel below at the same
    /// left edge. Elsewhere, such as in the list of all properties, the header and the editor have 4px outside like
    /// every property editor and 4px around them, so both line up with the headers and values of the rows around them.
    /// </summary>
    public static Control WithHeader(Visual editor, string header, string? description, Control content)
    {
        Control heading;
        Control layout;
        if (editor.GetVisualAncestors().Any(a => a.GetType().FullName == FieldsPanelTypeName))
        {
            var toggle = new ToggleButton { Content = header, IsChecked = true };
            toggle.Bind(StyledElement.ThemeProperty, toggle.GetResourceObservable("PropertyFieldExpanderToggleButton"));
            content[!Visual.IsVisibleProperty] = toggle[!ToggleButton.IsCheckedProperty];
            heading = toggle;
            layout = new StackPanel { Spacing = 8, Children = { toggle, content } };
        }
        else
        {
            heading = new TextBlock { Text = header, Margin = new Thickness(4, 4, 0, 0) };
            layout = new StackPanel
            {
                Margin = new Thickness(4, 0),
                Children = { heading, new Border { Padding = new Thickness(4), Child = content } },
            };
        }

        if (!string.IsNullOrEmpty(description))
            ToolTip.SetTip(heading, description);
        return layout;
    }

    /// <summary>Binds a property to a theme resource, so the control follows Beutl's theme and its light/dark switch.</summary>
    public static T WithResource<T>(T control, AvaloniaProperty property, string key)
        where T : Control
    {
        control.Bind(property, control.GetResourceObservable(key));
        return control;
    }
}
