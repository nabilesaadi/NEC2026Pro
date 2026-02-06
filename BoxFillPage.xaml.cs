using System;
using Microsoft.Maui.Controls;

namespace NEC2026Pro
{
    public partial class BoxFillPage : ContentPage
    {
        public BoxFillPage()
        {
            InitializeComponent();

            // Initialisation sécurisée de l'index du Picker
            if (WireSizePicker != null)
            {
                WireSizePicker.SelectedIndex = 1; // 12 AWG par défaut
            }
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // Vérification de la validité des entrées utilisateur
            if (double.TryParse(WireCountEntry?.Text, out double wires) &&
                double.TryParse(DeviceCountEntry?.Text, out double devices))
            {
                // Volume par conducteur (cu. in.) selon la Table 314.16(B) du NEC
                // Index 0: 14 AWG (2.00), Index 1: 12 AWG (2.25), Index 2: 10 AWG (2.50)
                double[] volumeFactors = { 2.00, 2.25, 2.50 };

                int selectedIndex = WireSizePicker?.SelectedIndex ?? 1;
                double factor = volumeFactors[selectedIndex];

                // Calcul standard : (Nombre de fils + (Nombre d'appareils * 2)) * Facteur de volume
                double requiredVolume = (wires + (devices * 2)) * factor;

                if (ResultLabel != null)
                {
                    ResultLabel.Text = $"{requiredVolume:F1} cu. in.";
                }

                // CORRECTION .NET 10 : Utilisation de FadeToAsync pour l'animation
                if (ResultBorder != null)
                {
                    ResultBorder.IsVisible = true;
                    // L'extension FadeTo est obsolète, on utilise FadeToAsync
                    await ResultBorder.FadeTo(1, 500);
                }
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            // Navigation asynchrone sécurisée
            await Navigation.PopAsync();
        }
    }
}