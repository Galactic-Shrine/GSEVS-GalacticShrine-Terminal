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
using GalacticShrine.Tests.Shared;
using GalacticShrine.UI.Terminal;
using RgbaCouleur = global::GalacticShrine.Structure.Couleur;
using TerminalCouleur = global::GalacticShrine.Structure.Terminal.Couleur;
using TerminalCouleurs = global::GalacticShrine.Terminal.Couleurs;
using TerminalFormat = global::GalacticShrine.Terminal.Format;
using TerminalSortie = global::GalacticShrine.Terminal.Sortie;

namespace GalacticShrine.Tests.Terminal;

public sealed class SortieEtFormatComplementsTests {

  [Fact(DisplayName = "Format | Ecrire | Avec Argument Formatte Le Texte")]
  public void Format_Ecrire_AvecArgument_FormatteLeTexte() {
    using var capture = new CaptureConsole();
    var format = new TerminalFormat(Theme.Sombre);

    format.Ecrire("Bonjour {0}", "Kizuna", TerminalCouleurs.Txt.Default);

    Assert.Equal("Bonjour Kizuna", capture.Texte);
  }

  [Fact(DisplayName = "Format | Aligner | Avec Argument Formatte Le Texte")]
  public void Format_Aligner_AvecArgument_FormatteLeTexte() {
    using var capture = new CaptureConsole();
    var format = new TerminalFormat(Theme.Sombre);

    format.Aligner(Alignement.Gauche, "Version {0}", "1.0", TerminalCouleurs.Txt.Default);

    Assert.Contains("Version 1.0", capture.Texte);
  }

  [Fact(DisplayName = "Sortie | Ecrire | Avec Reservation Et Argument Ecrit Le Texte Formate")]
  public void Sortie_Ecrire_AvecReservationEtArgument_EcritLeTexteFormate() {
    using var capture = new CaptureConsole();

    TerminalSortie.Ecrire(true, "Etat {0}", "OK");

    Assert.Contains("Etat OK", capture.Texte);
  }

  [Fact(DisplayName = "Couleur | Ansi Reset | Retourne Sequence Reset Ansi")]
  public void Couleur_AnsiReset_RetourneSequenceResetAnsi() {
    Assert.Equal("\u001b[0m", RgbaCouleur.AnsiReset);
  }

  [Fact(DisplayName = "Couleur Terminal | Constructeur | Expose Arriere Plan Et Premier Plan")]
  public void CouleurTerminal_Constructeur_ExposeArrierePlanEtPremierPlan() {
    var couleur = new TerminalCouleur(ConsoleColor.DarkBlue, ConsoleColor.Yellow);

    Assert.Equal(ConsoleColor.DarkBlue, couleur.ArrierePlan);
    Assert.Equal(ConsoleColor.Yellow, couleur.PremierPlan);
  }

  [Fact(DisplayName = "Format | Eclaircir | Ne Leve Pas Exception Quand La Console Nest Pas Redirigee")]
  public void Format_Eclaircir_NeLevePasExceptionQuandLaConsoleNestPasRedirigee() {
    if(Console.IsOutputRedirected) {
      return;
    }

    var format = new TerminalFormat(Theme.Sombre);

    Exception? exception = Record.Exception(() => format.Eclaircir());

    Assert.Null(exception);
  }
}
