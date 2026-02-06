using System;
using Microsoft.Maui.Controls;

namespace NEC2026Pro
{
    public partial class ConduitFillPage : ContentPage
    {
        public ConduitFillPage()
        {
            InitializeComponent();

            // Sélection par défaut pour éviter les valeurs nulles au premier calcul
            if (SizePicker != null) SizePicker.SelectedIndex = 1; // 3/4" EMT
            if (WirePicker != null) WirePicker.SelectedIndex = 1; // 12 AWG
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // Matrice de calcul simplifiée selon le NEC Annex C
            // Structure : [Index du Gauge][Index de la taille du Conduit]
            int[,] limitTable = {
                { 12, 22, 35 }, // 14 AWG
                { 9, 16, 26 },  // 12 AWG
                { 6, 10, 17 }   // 10 AWG
            };

            // Vérification que l'utilisateur a sélectionné des options
            if (WirePicker?.SelectedIndex != -1 && SizePicker?.SelectedIndex != -1)
            {
                int wireIndex = WirePicker.SelectedIndex;
                int sizeIndex = SizePicker.SelectedIndex;

                int maxWires = limitTable[wireIndex, sizeIndex];

                if (ResultLabel != null)
                {
                    ResultLabel.Text = $"{maxWires} Wires Max";
                }

                // CORRECTION .NET 10 : Utilisation de FadeTo pour l'animation asynchrone
                if (ResultBorder != null)
                {
                    ResultBorder.IsVisible = true;
                    // On s'assure que l'animation est bien attendue (await)
                    await ResultBorder.FadeTo(1, 500);
                }
            }
        }

        /// <summary>
        /// Retourne au Dashboard principal
        /// </summary>
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}