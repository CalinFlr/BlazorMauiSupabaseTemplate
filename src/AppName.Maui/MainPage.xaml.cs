using Microsoft.AspNetCore.Components.WebView.Maui;

namespace AppName.Maui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        var blazorWebView = new BlazorWebView
        {
            HostPage = "wwwroot/index.html"
        };

        blazorWebView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(AppName.UI.Routes)
        });

        Content = blazorWebView;
    }
}
