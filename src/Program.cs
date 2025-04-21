using System;
using SkiaSharp;

using Terminal.Gui;
using Sourell.Views;
using System.Runtime.InteropServices;

namespace Sourell;

public static class Program {

    #pragma warning disable
    private static Toplevel Top;
    static void Main() {
        Application.Init();
        Top = Application.Top;
        Top.ColorScheme = new ColorScheme() { Normal = new Terminal.Gui.Attribute(Color.Gray, Color.Black), Disabled = new Terminal.Gui.Attribute(Color.Black, Color.DarkGray)};
        
        var windows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        #if windows
        Console.SetWindowSize(200, 100);
        Console.SetBufferSize(200, 100);
        #else
        Console.Write("\x1b[8;100;200t");
        #endif
        
        var bar = new MainView(Top.ColorScheme);
        Top.Add(bar);
        Application.Run();
        Application.Shutdown();
    }

    public static void UpdateColorScheme() {

    }
}