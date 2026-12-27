# SmoothBattery

**Français** · [English](README.md) · [Télécharger](https://github.com/Flyander/SmoothBattery/releases/latest) · [Vidéo MP4](https://github.com/Flyander/SmoothBattery/releases/download/v1.1.0/smoothbattery-fr.mp4)

![Dans Smooth, un clic sur la souris affiche le niveau du casque et de la souris.](media/smoothbattery-fr.webp)

*Démonstration animée avec des données fictives et des éléments rendus par [Smooth](https://github.com/fursonek/smooth) et SmoothBattery.*

Affiche les niveaux de batterie des périphériques sans fil dans la barre de [Smooth](https://github.com/fursonek/smooth) sous Windows 11 x64. [BatteryHub](https://github.com/krisgfx9/Wireless-Device-Battery-Monitor) fournit les mesures en arrière-plan. Les deux applications restent indépendantes.

## Installation

1. Lancez BatteryHub et vérifiez que les périphériques apparaissent dans son tableau de bord. Lancez Smooth avec le remplacement de la barre des tâches activé.
2. Téléchargez [SmoothBattery.exe](https://github.com/Flyander/SmoothBattery/releases/latest/download/SmoothBattery.exe) et placez-le dans un dossier permanent. Conservez son nom pour que les épingles restent valides. Le binaire est compilé localement et sans signature numérique.
3. Lancez-le puis ouvrez les réglages de Smooth, rubrique **Barre → Icônes de la zone de notification**. Épinglez le symbole et le niveau de chaque appareil dans cet ordre. Il y a quatre entrées pour un casque et une souris.
4. Pour un lancement à la connexion, placez un raccourci vers le fichier dans le dossier Windows `shell:startup`.

## Langue

Le widget suit la langue de Windows au premier lancement. Il utilise le français sur un système francophone et l’anglais dans les autres cas. Pour changer de langue, faites un clic droit sur une icône du widget et choisissez **Langue → Français**, **English** ou **Langue de Windows**. Le réglage est conservé dans `%LOCALAPPDATA%\SmoothBattery\language.txt`.

## Utilisation

Le casque est violet et la souris turquoise. Le rouge signale une batterie à 20 % ou moins, le vert une charge en cours et le gris une mesure ancienne ou un appareil indisponible. Les autres types utilisent un pictogramme de batterie. Survolez une icône pour identifier le périphérique. Cliquez pour afficher le détail de tous les appareils. Un clic droit permet de quitter le widget.

Les emplacements suivent l’ordre des périphériques dans BatteryHub. Un nouvel appareil peut nécessiter deux épingles supplémentaires. Smooth peut regrouper les icônes si l’espace disponible est limité.

## Diagnostic

Le widget lit toutes les trois secondes le fichier local `WirelessBattery\status.json` dans les données locales de l’utilisateur ou dans le cache local du paquet Microsoft Store de BatteryHub. Il ne communique pas avec un serveur. En l’absence du fichier ou après quinze minutes sans actualisation, les icônes disparaissent. Gardez BatteryHub ouvert.

Après un redémarrage de Smooth ou de l’Explorateur, le widget réenregistre ses icônes. Consultez `%LOCALAPPDATA%\SmoothBattery\status.txt` pour voir le processus qui héberge la zone de notification et le nombre d’icônes enregistrées. Si les icônes sont enregistrées mais invisibles, vérifiez les épingles dans Smooth.

## Compilation et retrait

Exécutez `build.cmd` sous Windows 11 x64 avec le compilateur .NET Framework 4.x fourni par Windows. Le programme utilise Windows Forms et les API de notification de Windows. Versions testées avec Smooth 0.6.0 et BatteryHub 1.1.5.

Pour retirer le widget, quittez-le par clic droit, retirez les épingles dans Smooth, puis supprimez le raccourci éventuel et l’exécutable. Le fichier de diagnostic peut aussi être supprimé.
