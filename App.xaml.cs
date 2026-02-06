namespace NEC2026Pro;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // On lance ton interface "MainShell" (le nouveau nom propre)
        return new Window(new MainShell());
    }
}