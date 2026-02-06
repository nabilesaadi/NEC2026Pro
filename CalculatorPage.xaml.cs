using System;
using Microsoft.Maui.Controls;

namespace NEC2026Pro
{
    public partial class CalculatorPage : ContentPage
    {
        public CalculatorPage()
        {
            InitializeComponent();
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // Validation des entrées numériques pour la tension, le courant et la distance
            if (double.TryParse(VoltageEntry?.Text, out double v) &&
                double.TryParse(CurrentEntry?.Text, out double i) &&
                double.TryParse(DistanceEntry?.Text, out double d))
            {
                // Formule de chute de tension (Voltage Drop) simplifiée : (2 * L * R * I) / 1000
                // Note : 1.29 Ohms/1000ft est la résistance standard pour du cuivre 12 AWG
                double resistance = 1.29;
                double drop = (2 * d * resistance * i) / 1000;
                double percent = (drop / v) * 100;

                // Mise à jour de l'affichage des résultats
                if (DropLabel != null)
                    DropLabel.Text = $"{drop:F2} V Drop";

                if (PercentLabel != null)
                    PercentLabel.Text = $"{percent:F2}% Loss";

                // AFFICHAGE ET ANIMATION SÉCURISÉE .NET 10
                if (ResultBorder != null)
                {
                    ResultBorder.IsVisible = true;
                    // On utilise FadeToAsync comme exigé par les nouvelles règles de ViewExtensions
                    await ResultBorder.FadeTo(1, 500);
                }
            }
        }

        /// <summary>
        /// Retourne à la page précédente avec une transition asynchrone
        /// </summary>
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}