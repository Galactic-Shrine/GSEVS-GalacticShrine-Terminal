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

using GalacticShrine.Enumeration;
using GalacticShrine.Structure.Terminal;
using GalacticShrine.Terminal;
using GalacticShrine.Tests.Shared;
using GalacticShrine.UI.Terminal;

namespace GalacticShrine.Tests.Terminal;

public sealed class FormatTests {

  [Fact(DisplayName = "Format | Ecrire2 Couleur | Ecrit Le Texte")]
  public void Format_Ecrire2Couleur_EcritLeTexte() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.Ecrire2Couleur("Texte couleur", Couleurs.Txt.Red, Couleurs.Bg.Blue);

    Assert.Equal("Texte couleur", capture.Texte);
  }

  [Fact(DisplayName = "Format | Ecrire2 Couleur Avec Reservation | Ecrit Une Ligne Complete")]
  public void Format_Ecrire2CouleurAvecReservation_EcritUneLigneComplete() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.Ecrire2Couleur(true, "Reserve", Couleurs.Txt.Green, Couleurs.Bg.Default);

    Assert.Contains("Reserve", capture.Texte);
  }

  [Fact(DisplayName = "Format | Aligner Centre | Ecrit Le Texte")]
  public void Format_AlignerCentre_EcritLeTexte() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.Aligner(Alignement.Centre, "Centre");

    Assert.Contains("Centre", capture.Texte);
  }

  [Fact(DisplayName = "Format | Aligner2 Couleur Droite | Ecrit Le Texte")]
  public void Format_Aligner2CouleurDroite_EcritLeTexte() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.Aligner2Couleur(Alignement.Droite, "Droite", Couleurs.Txt.Yellow, Couleurs.Bg.Default);

    Assert.Contains("Droite", capture.Texte);
  }

  [Fact(DisplayName = "Format | Aligner La Division | Ecrit Les Deux Parties")]
  public void Format_AlignerLaDivision_EcritLesDeuxParties() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.AlignerLaDivision("Gauche|Droite");

    Assert.Contains("Gauche", capture.Texte);
    Assert.Contains("Droite", capture.Texte);
  }

  [Fact(DisplayName = "Format | Enveloppement | Ecrit Le Texte A Envelopper")]
  public void Format_Enveloppement_EcritLeTexteAEnvelopper() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.Enveloppement("Message enveloppe");

    Assert.Contains("Message enveloppe", capture.Texte);
  }

  [Fact(DisplayName = "Format | Ligne Separatrice Decoree | Ecrit Le Caractere Demande")]
  public void Format_LigneSeparatriceDecoree_EcritLeCaractereDemande() {
    using var capture = new CaptureConsole();
    var format = new Format(Theme.Sombre);

    format.LigneSeparatriceDecoree('*');

    Assert.Contains('*', capture.Texte);
  }

  [Fact(DisplayName = "Sortie | Aligner | Ecrit Le Texte")]
  public void Sortie_Aligner_EcritLeTexte() {
    using var capture = new CaptureConsole();

    Sortie.Aligner(Alignement.Gauche, "Texte aligne");

    Assert.Contains("Texte aligne", capture.Texte);
  }

  [Fact(DisplayName = "Sortie | Extreme | Ecrit Les Deux Cotes")]
  public void Sortie_Extreme_EcritLesDeuxCotes() {
    using var capture = new CaptureConsole();

    Sortie.Extreme("Gauche", "Droite");

    Assert.Contains("Gauche", capture.Texte);
    Assert.Contains("Droite", capture.Texte);
  }

  [Fact(DisplayName = "Theme Params | Ajouter Couleur | Utilise Les Valeurs Par Defaut Quand Null")]
  public void ThemeParams_AjouterCouleur_UtiliseLesValeursParDefautQuandNull() {
    var theme = new ThemeSombre(false);

    Couleur couleur = theme.AjouterCouleur(null, ConsoleColor.Red);

    Assert.Equal(ConsoleColor.Black, couleur.ArrierePlan);
    Assert.Equal(ConsoleColor.Red, couleur.PremierPlan);
  }

  [Fact(DisplayName = "Theme Params | Ajouter Couleur | Utilise Le Fond Et Le Texte Fournis")]
  public void ThemeParams_AjouterCouleur_UtiliseLeFondEtLeTexteFournis() {
    var theme = new ThemeLumineux(false);

    Couleur couleur = theme.AjouterCouleur(ConsoleColor.DarkBlue, ConsoleColor.Yellow);

    Assert.Equal(ConsoleColor.DarkBlue, couleur.ArrierePlan);
    Assert.Equal(ConsoleColor.Yellow, couleur.PremierPlan);
  }
}
