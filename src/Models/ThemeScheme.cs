using Terminal.Gui.Drawing;
using Attribute = Terminal.Gui.Drawing.Attribute;

namespace Sourell.Models;

public class ThemeScheme {
    public Attribute Normal;
    public Attribute Disabled;

    public ThemeScheme(Attribute normal, Attribute disabled) {
        Normal = normal;
        Disabled = disabled;
    }

    public Scheme ConvertToColorScheme() => new Scheme() { Normal = Normal, Disabled = Disabled };
}