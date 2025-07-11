using System;
using Terminal.Gui.Views;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;

namespace Sourell.Views;
public class MainView : Window{
    public MainView(Scheme scheme)
    {
        Title = "Sourell - Main Menu";

        X = 0;
        Y = 1;

        Width = Dim.Fill();
        Height = Dim.Fill() != null ? Dim.Fill()! - 1 : 0;

        SetScheme(scheme);
    }
}