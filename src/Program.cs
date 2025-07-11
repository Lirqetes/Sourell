using System;
using System.Runtime.InteropServices;

using SkiaSharp;
using Terminal.Gui.Input;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.Views;
using Attribute = Terminal.Gui.Drawing.Attribute;

using Sourell.Views;

namespace Sourell;

public static class Program {

    #pragma warning disable
    private static Scheme _scheme;
    static void Main() {
        Application.Init(null, "v2net");
        Toplevel top = new();
        _scheme = new Scheme() { Normal = new Attribute(Color.Parse("#C86432"), Color.Parse("rgb(47,42,51)")), Disabled = new Attribute(Color.Parse("#C86432"), Color.Parse("rgb(47,42,51)"))};
        var windows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        #if windows
        Console.SetWindowSize(200, 100);
        Console.SetBufferSize(200, 100);
        #else
        Console.Write("\x1b[8;45;175t");
        #endif

        List<MenuBarItem> menu = new() {
            // Example 1 item with items
            new ("Example 1", new MenuItem[] {
                new("Item 1", "", () => { Console.WriteLine("Example1 Hello from Item1"); }),
                new("Item 2", "", () => { Console.WriteLine("Example1 Hello from Item2"); }),
                new("Item 3", "", () => { Console.WriteLine("Example1 Hello from Item3"); }, shortcutKey: Key.N.WithCtrl)
            }),

            // Example 2 with Action
            new ("Example 2", "", () => { Console.WriteLine("Example2 Hello"); }),
            new ("Exit", "", () => { Application.Shutdown(); })
        };

        MenuBar bar = new();
        bar.Menus = menu.ToArray();
        bar.SetScheme(_scheme);

        var mainView = new MainView(_scheme);

        top.Add(bar);
        top.Add(mainView);

        Application.Run(top);
        Application.Shutdown();
    }

    // TODO: make a color scheme update method
    public static void UpdateColorScheme() {

    }
}