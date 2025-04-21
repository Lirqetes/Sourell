using System;
using Terminal.Gui;

namespace Sourell.Views;
public class MainView : Window {
    public MainView(ColorScheme scheme) {
        Title = "Sourell - Main Menu";

        X = 0;
        Y = 1;

        Width = Dim.Fill();
        Height = Dim.Fill() - 1;
        ColorScheme = scheme;
    }
}