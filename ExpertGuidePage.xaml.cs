using System;
using Microsoft.Maui.Controls;

namespace NEC2026Pro
{
    public partial class ExpertGuidePage : ContentPage
    {
        public ExpertGuidePage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Logique de recherche en temps réel pour le Code Finder
        /// Filtre dynamiquement les articles du NEC 2026
        /// </summary>
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            // Sécurisation de la chaîne de recherche
            string searchTerm = e.NewTextValue?.ToLower() ?? "";

            if (ResultsContainer == null) return;

            // Optimisation de la boucle de recherche pour .NET 10
            foreach (var child in ResultsContainer.Children)
            {
                if (child is Border card)
                {
                    // Exploration sécurisée du contenu de la carte (Border -> StackLayout -> Labels)
                    var stack = card.Content as VerticalStackLayout;
                    if (stack != null)
                    {
                        bool matches = false;

                        // Recherche dans chaque Label de la carte pour une correspondance partielle
                        foreach (var item in stack.Children)
                        {
                            if (item is Label lbl && !string.IsNullOrEmpty(lbl.Text))
                            {
                                if (lbl.Text.ToLower().Contains(searchTerm))
                                {
                                    matches = true;
                                    break;
                                }
                            }
                        }

                        // Mise à jour de la visibilité sans redessiner toute la page
                        card.IsVisible = matches || string.IsNullOrWhiteSpace(searchTerm);
                    }
                }
            }
        }

        /// <summary>
        /// Retour au Dashboard principal avec navigation asynchrone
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