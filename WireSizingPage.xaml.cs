using System;
using Microsoft.Maui.Controls;

namespace NEC2026Pro
{
    public partial class WireSizingPage : ContentPage
    {
        public WireSizingPage()
        {
            InitializeComponent();

            // Définit le Cuivre par défaut pour éviter les erreurs de calcul initiales
            if (MaterialPicker != null)
            {
                MaterialPicker.SelectedIndex = 0;
            }
        }

        private async void OnSizeClicked(object sender, EventArgs e)
        {
            // Validation de l'entrée d'ampérage
            if (double.TryParse(AmpsEntry?.Text, out double amps))
            {
                string size = "Unknown";
                bool isCopper = MaterialPicker?.SelectedIndex == 0;

                // Logique basée sur la Table 310.16 du NEC (Terminaisons à 75°C)
                if (isCopper)
                {
                    if (amps <= 15) size = "14 AWG";
                    else if (amps <= 20) size = "12 AWG";
                    else if (amps <= 30) size = "10 AWG";
                    else if (amps <= 50) size = "8 AWG";
                    else if (amps <= 65) size = "6 AWG";
                    else if (amps <= 85) size = "4 AWG";
                    else if (amps <= 100) size = "3 AWG";
                    else if (amps <= 115) size = "2 AWG";
                    else size = "Consult Table";
                }
                else
                { // Aluminium
                    if (amps <= 15) size = "12 AWG";
                    else if (amps <= 25) size = "10 AWG";
                    else if (amps <= 40) size = "8 AWG";
                    else if (amps <= 50) size = "6 AWG";
                    else if (amps <= 65) size = "4 AWG";
                    else if (amps <= 75) size = "3 AWG";
                    else if (amps <= 90) size = "2 AWG";
                    else if (amps <= 100) size = "1 AWG";
                    else size = "Consult Table";
                }

                if (ResultLabel != null)
                {
                    ResultLabel.Text = $"Size: {size}";
                }

                // CORRECTION .NET 10 : Utilisation de FadeToAsync pour la fluidité
                if (ResultBorder != null)
                {
                    ResultBorder.IsVisible = true;
                    // On utilise 'await' pour garantir que l'animation se termine proprement
                    await ResultBorder.FadeTo(1, 500);
                }
            }
        }

        /// <summary>
        /// Retourne au menu principal avec une transition propre
        /// </summary>
        private async void OnBackClicked(object sender, EventArgs e)
        {
            if (Navigation != null)
            {
                await Navigation.PopAsync();
            }
        }
    }
}