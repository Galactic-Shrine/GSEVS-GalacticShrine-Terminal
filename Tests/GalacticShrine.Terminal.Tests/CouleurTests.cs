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

using RgbaCouleur = GalacticShrine.Structure.Couleur;

namespace GalacticShrine.Tests.Terminal;

public sealed class CouleurTests {

  [Fact(DisplayName = "Couleur | Constructeur | Expose Rgba Et Alias")]
  public void Couleur_Constructeur_ExposeRgbaEtAlias() {
    var couleur = new RgbaCouleur(10, 20, 30, 40);

    Assert.Equal(10, couleur.Rouge);
    Assert.Equal(20, couleur.Vert);
    Assert.Equal(30, couleur.Bleu);
    Assert.Equal(40, couleur.Alpha);
    Assert.Equal(couleur.Rouge, couleur.R);
    Assert.Equal(couleur.Vert, couleur.G);
    Assert.Equal(couleur.Bleu, couleur.B);
    Assert.Equal(couleur.Alpha, couleur.A);
  }

  [Fact(DisplayName = "Couleur | Avec Alpha | Retourne Une Nouvelle Couleur")]
  public void Couleur_AvecAlpha_RetourneUneNouvelleCouleur() {
    var origine = new RgbaCouleur(10, 20, 30, 255);

    RgbaCouleur modifiee = origine.AvecAlpha(128);

    Assert.Equal(new RgbaCouleur(10, 20, 30, 128), modifiee);
    Assert.Equal(255, origine.Alpha);
  }

  [Theory(DisplayName = "Couleur | Vers Hex | Retourne Le Format Attendu")]
  [InlineData(255, 0, 170, 255, true, true, "#FFFF00AA")]
  [InlineData(255, 0, 170, 255, false, true, "#FF00AA")]
  [InlineData(255, 0, 170, 255, false, false, "FF00AA")]
  public void Couleur_VersHex_RetourneLeFormatAttendu(byte rouge, byte vert, byte bleu, byte alpha, bool inclureAlpha, bool prefixeDiese, string attendu) {
    var couleur = new RgbaCouleur(rouge, vert, bleu, alpha);

    string resultat = couleur.VersHex(inclureAlpha, prefixeDiese);

    Assert.Equal(attendu, resultat);
  }

  [Theory(DisplayName = "Couleur | Depuis Hex | Parse Les Formats Valides")]
  [InlineData("#F0A", 255, 0, 170, 255)]
  [InlineData("8F0A", 255, 0, 170, 136)]
  [InlineData("#FF00AA", 255, 0, 170, 255)]
  [InlineData("80FF00AA", 255, 0, 170, 128)]
  public void Couleur_DepuisHex_ParseLesFormatsValides(string hex, byte rouge, byte vert, byte bleu, byte alpha) {
    RgbaCouleur couleur = RgbaCouleur.DepuisHex(hex);

    Assert.Equal(new RgbaCouleur(rouge, vert, bleu, alpha), couleur);
  }

  [Theory(DisplayName = "Couleur | Depuis Hex | Avec Format Invalide Leve Format Exception")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("#12")]
  [InlineData("#GG00AA")]
  public void Couleur_DepuisHex_AvecFormatInvalide_LeveFormatException(string? hex) {
    Assert.Throws<FormatException>(() => RgbaCouleur.DepuisHex(hex!));
  }

  [Fact(DisplayName = "Couleur | Essayer Depuis Hex | Avec Valeur Invalide Retourne False")]
  public void Couleur_EssayerDepuisHex_AvecValeurInvalide_RetourneFalse() {
    bool resultat = RgbaCouleur.EssayerDepuisHex("#GG00AA", out RgbaCouleur couleur);

    Assert.False(resultat);
    Assert.Equal(default, couleur);
  }

  [Fact(DisplayName = "Couleur | Est Opaque Et Est Transparent | Fonctionnent")]
  public void Couleur_EstOpaqueEtEstTransparent_Fonctionnent() {
    Assert.True(new RgbaCouleur(1, 2, 3, 255).EstOpaque);
    Assert.False(new RgbaCouleur(1, 2, 3, 128).EstOpaque);
    Assert.True(new RgbaCouleur(1, 2, 3, 0).EstTransparent);
    Assert.False(new RgbaCouleur(1, 2, 3, 1).EstTransparent);
  }

  [Fact(DisplayName = "Couleur | Composer Sur | Applique Le Canal Alpha")]
  public void Couleur_ComposerSur_AppliqueLeCanalAlpha() {
    var premierPlan = new RgbaCouleur(255, 0, 0, 128);
    var fond = new RgbaCouleur(0, 0, 255);

    RgbaCouleur resultat = premierPlan.ComposerSur(fond);

    Assert.InRange(resultat.Rouge, 127, 128);
    Assert.Equal(0, resultat.Vert);
    Assert.InRange(resultat.Bleu, 126, 127);
    Assert.Equal(255, resultat.Alpha);
  }

  [Fact(DisplayName = "Couleur | Sequences Ansi | Retournent Des Sequences24 Bits")]
  public void Couleur_SequencesAnsi_RetournentDesSequences24Bits() {
    var couleur = new RgbaCouleur(10, 20, 30);

    Assert.Equal("\u001b[38;2;10;20;30m", couleur.VersAnsiPremierPlan());
    Assert.Equal("\u001b[48;2;10;20;30m", couleur.VersAnsiArrierePlan());
  }

  [Fact(DisplayName = "Couleur | Sequence Ansi Avec Alpha Sans Fond | Leve Invalid Operation Exception")]
  public void Couleur_SequenceAnsiAvecAlphaSansFond_LeveInvalidOperationException() {
    var couleur = new RgbaCouleur(10, 20, 30, 128);

    Assert.Throws<InvalidOperationException>(() => couleur.VersAnsiPremierPlan());
    Assert.Throws<InvalidOperationException>(() => couleur.VersAnsiArrierePlan());
  }

  [Fact(DisplayName = "Couleur | Equals Et Get Hash Code | Sont Coherents")]
  public void Couleur_EqualsEtGetHashCode_SontCoherents() {
    var gauche = new RgbaCouleur(1, 2, 3, 4);
    var droite = new RgbaCouleur(1, 2, 3, 4);
    var autre = new RgbaCouleur(4, 3, 2, 1);

    Assert.True(gauche.Equals(droite));
    Assert.True(gauche == droite);
    Assert.True(gauche != autre);
    Assert.Equal(gauche.GetHashCode(), droite.GetHashCode());
  }

  [Fact(DisplayName = "Couleur | Vers Console Color Approx | Retourne La Couleur La Plus Proche")]
  public void Couleur_VersConsoleColorApprox_RetourneLaCouleurLaPlusProche() {
    ConsoleColor resultat = new RgbaCouleur(255, 0, 0).VersConsoleColorApprox();

    Assert.Equal(ConsoleColor.DarkRed, resultat);
  }
}
