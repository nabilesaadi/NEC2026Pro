namespace NEC2026Pro;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Garde uniquement tes méthodes de navigation vers les pages
    private async void OnOpenCalculatorClicked(object sender, EventArgs e) => await Navigation.PushAsync(new CalculatorPage());
    private async void OnViewGuideClicked(object sender, EventArgs e) => await Navigation.PushAsync(new ExpertGuidePage());
    private async void OnOpenLoadCalcClicked(object sender, EventArgs e) => await Navigation.PushAsync(new LoadCalcPage());
    private async void OnOpenWireSizingClicked(object sender, EventArgs e) => await Navigation.PushAsync(new WireSizingPage());
    private async void OnOpenConduitFillClicked(object sender, EventArgs e) => await Navigation.PushAsync(new ConduitFillPage());
    private async void OnOpenBoxFillClicked(object sender, EventArgs e) => await Navigation.PushAsync(new BoxFillPage());
}