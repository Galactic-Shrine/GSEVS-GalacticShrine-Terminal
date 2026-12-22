/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using GalacticShrine.Terminal;
using GalacticShrine.Tests.Shared;
using GalacticShrine.UI.Terminal;

namespace GalacticShrine.Tests.Terminal;

public sealed class ThemeTests {

  [Fact(DisplayName = "Format | Retablir Couleur | Ne Leve Pas Exception")]
  public void Format_RetablirCouleur_NeLevePasException() {
    var format = new Format(Theme.Sombre);

    Exception? exception = Record.Exception(() => format.RetablirCouleur());

    Assert.Null(exception);
  }

  [Fact(DisplayName = "Format | Enveloppement2 Couleur | Ecrit Le Texte")]
  public void Format_Enveloppement2Couleur_EcritLeTexte() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.Enveloppement2Couleur("Message couleur", Couleurs.Txt.Green, Couleurs.Bg.Default);

    Assert.Contains("Message couleur", capture.Texte);
  }

  [Fact(DisplayName = "Format | Ligne Separatrice | Ecrit Une Ligne")]
  public void Format_LigneSeparatrice_EcritUneLigne() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.LigneSeparatrice();

    Assert.NotEmpty(capture.Texte);
  }

  [Fact(DisplayName = "Sortie | Ligne Separatrice | Ecrit Une Ligne")]
  public void Sortie_LigneSeparatrice_EcritUneLigne() {
    using var capture = new CaptureConsole();

    Sortie.LigneSeparatrice();

    Assert.NotEmpty(capture.Texte);
  }

  [Fact(DisplayName = "Theme Params | Retablir Couleur | Ne Leve Pas Exception")]
  public void ThemeParams_RetablirCouleur_NeLevePasException() {
    var theme = new ThemeSombre(false);

    Exception? exception = Record.Exception(() => theme.RetablirCouleur());

    Assert.Null(exception);
  }

  [Fact(DisplayName = "Theme Sombre | Definir Les Couleurs Et Composants | Renseigne Le Dictionnaire")]
  public void ThemeSombre_DefinirLesCouleursEtComposants_RenseigneLeDictionnaire() {
    var theme = new ThemeSombre(false);
    theme.Couleurs.Clear();

    theme.DefinirLesCouleurs();
    theme.DefinirLesComposants();

    Assert.True(theme.Couleurs.ContainsKey(Couleurs.Txt.Default));
    Assert.True(theme.Couleurs.ContainsKey(Couleurs.Bg.Default));
  }

  [Fact(DisplayName = "Theme Lumineux | Definir Les Couleurs Et Composants | Renseigne Le Dictionnaire")]
  public void ThemeLumineux_DefinirLesCouleursEtComposants_RenseigneLeDictionnaire() {
    var theme = new ThemeLumineux(false);
    theme.Couleurs.Clear();

    theme.DefinirLesCouleurs();
    theme.DefinirLesComposants();

    Assert.True(theme.Couleurs.ContainsKey(Couleurs.Txt.Default));
    Assert.True(theme.Couleurs.ContainsKey(Couleurs.Bg.Default));
  }
}
