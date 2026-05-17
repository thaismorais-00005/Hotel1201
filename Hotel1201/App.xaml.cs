namespace Hotel1201;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        Window window = new Window(new AppShell());

        window.Width = 400;
        window.Height = 600;

        return window;
    }
}