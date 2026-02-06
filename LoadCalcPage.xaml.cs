using System;
using Microsoft.Maui.Controls;

namespace NEC2026Pro
{
    public partial class LoadCalcPage : ContentPage
    {
        public LoadCalcPage()
        {
            InitializeComponent();
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // 1. Validation sécurisée des entrées utilisateur
            if (double.TryParse(AreaEntry?.Text, out double area) &&
                double.TryParse(CircuitsEntry?.Text, out double circuits))
            {
                // 2. Calculs conformes au NEC 2026 Standard
                // Art. 120.12 : 3 VA par pied carré pour l'éclairage général
                // Art. 120.52 : 1500 VA par circuit de petits appareils
                double lightingLoad = area * 3;
                double applianceLoad = circuits * 1500;
                double totalVA = lightingLoad + applianceLoad;

                // 3. Mise à jour de l'affichage avec formatage professionnel
                if (TotalVALabel != null)
                {
                    TotalVALabel.Text = $"{totalVA:N0} VA";
                }

                if (AmpsLabel != null)
                {
                    // Calcul de l'intensité sur un système monophasé 240V
                    double amps = Math.Round(totalVA / 240, 1);
                    AmpsLabel.Text = $"{amps} Amps @ 240V";
                }

                // 4. Animation d'apparition corrigée pour .NET 10
                if (ResultBorder != null)
                {
                    ResultBorder.IsVisible = true;
                    // On utilise la version asynchrone attendue par le compilateur
                    await ResultBorder.FadeTo(1, 500);
                }
            }
        }

        /// <summary>
        /// Retourne au menu principal avec une transition asynchrone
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