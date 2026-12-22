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

using System;
using GalacticShrine.Structure.Terminal;
using GalacticShrine.Terminal;
using GalacticShrine.Tests.Shared;
using GalacticShrine.UI.Terminal;
using Xunit;
using TerminalDecorateur = global::GalacticShrine.Terminal.Decorateur;
using TerminalInfo = global::GalacticShrine.Terminal.Terminal;

namespace GalacticShrine.Tests.Terminal;

public sealed class TerminalTests {

	[Fact(DisplayName = "Couleurs | Txt Status | Retourne Primaire Ou Sourdine")]
	public void Couleurs_TxtStatus_RetournePrimaireOuSourdine() {

		Assert.Equal(Couleurs.Txt.Primaire, Couleurs.TxtStatus(true));
		Assert.Equal(Couleurs.Txt.Sourdine, Couleurs.TxtStatus(false));
	}

	[Fact(DisplayName = "Terminal | Theme Sombre | Expose Les Couleurs Attendues")]
	public void ThemeSombre_ExposeLesCouleursAttendues() {

		var ThemeTerminal = Theme.Sombre;

		Assert.NotNull(ThemeTerminal.Couleurs);
		Assert.True(ThemeTerminal.Couleurs.ContainsKey(Couleurs.Txt.Default));
		Assert.True(ThemeTerminal.Couleurs.ContainsKey(Couleurs.Bg.Default));

		Couleur CouleurTexteParDefaut = ThemeTerminal.Couleurs[Couleurs.Txt.Default];
		Assert.Equal(ConsoleColor.Black, CouleurTexteParDefaut.ArrierePlan);
		Assert.Equal(ConsoleColor.White, CouleurTexteParDefaut.PremierPlan);
	}

	[Fact(DisplayName = "Terminal | Theme Lumineux | Expose Les Couleurs Attendues")]
	public void ThemeLumineux_ExposeLesCouleursAttendues() {

		var ThemeTerminal = Theme.Lumineux;

		Assert.NotNull(ThemeTerminal.Couleurs);
		Assert.True(ThemeTerminal.Couleurs.ContainsKey(Couleurs.Txt.Default));
		Assert.True(ThemeTerminal.Couleurs.ContainsKey(Couleurs.Bg.Default));

		Couleur CouleurTexteParDefaut = ThemeTerminal.Couleurs[Couleurs.Txt.Default];
		Assert.Equal(ConsoleColor.White, CouleurTexteParDefaut.ArrierePlan);
		Assert.Equal(ConsoleColor.Black, CouleurTexteParDefaut.PremierPlan);
	}

	[Fact(DisplayName = "Sortie | Ecrire | Ecrit Dans La Console")]
	public void Sortie_Ecrire_EcritDansLaConsole() {

		using var ConsoleCapture = new CaptureConsole();

		Sortie.Ecrire("Bonjour {0}", "Kizuna");

		Assert.Equal("Bonjour Kizuna", ConsoleCapture.Texte);
	}

	[Fact(DisplayName = "Terminal | Controleur | Est Non Vide")]
	public void Terminal_Controleur_EstNonVide() {

		Assert.False(string.IsNullOrWhiteSpace(TerminalInfo.Controleur));
		Assert.Equal("# ", TerminalInfo.InviteControleur);
	}

	[Fact(DisplayName = "Decorateur | Avec Texte Null | Leve Argument Null Exception")]
	public void Decorateur_AvecTexteNull_LeveArgumentNullException() {

		Assert.Throws<ArgumentNullException>(() => TerminalDecorateur.Texte(null!));
	}

	[Fact(DisplayName = "Terminal | Afficher Controleur | Ecrit Le Controleur Et L Invite")]
	public void AfficherControleur_EcritLeControleurEtLInvite() {

		using var ConsoleCapture = new CaptureConsole();
		var FormatTerminal = new Format(Theme.Sombre);

		TerminalInfo.AfficherControleur(FormatTerminal);

		Assert.Contains(TerminalInfo.Controleur, ConsoleCapture.Texte);
		Assert.EndsWith(TerminalInfo.InviteControleur, ConsoleCapture.Texte);
	}

	[Fact(DisplayName = "Format | Avec Theme Null | Leve Argument Null Exception")]
	public void Format_AvecThemeNull_LeveArgumentNullException() {

		Assert.Throws<ArgumentNullException>(() => new Format(null!));
	}
}
