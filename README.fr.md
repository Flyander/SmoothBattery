# SmoothBattery

[English](README.md) · [Télécharger pour Windows x64](https://github.com/Flyander/SmoothBattery/releases/latest/download/SmoothBattery.exe) · [Démo à 60 images/s](https://github.com/Flyander/SmoothBattery/releases/download/v1.1.0/smoothbattery-fr-60fps.mp4)

SmoothBattery affiche dans la barre [Smooth](https://github.com/fursonek/smooth) les niveaux de batterie relevés par [BatteryHub](https://github.com/krisgfx9/Wireless-Device-Battery-Monitor). Cliquez sur une icône pour voir tous vos appareils et repérer ceux qui sont en charge.

![Un clic ouvre le panneau des batteries. L’icône de la souris passe au vert au début de la charge.](media/smoothbattery-fr.webp)

## Installation

Sous Windows 11 x64, activez le remplacement de la barre des tâches dans Smooth. Lancez BatteryHub et vérifiez que vos appareils apparaissent dans son tableau de bord.

1. Enregistrez `SmoothBattery.exe` dans un dossier permanent et lancez-le. L’exécutable n’est pas signé.
2. Dans Smooth, ouvrez **Paramètres → Barre → Icônes de la zone de notification**.
3. Épinglez l’icône de chaque appareil, puis son pourcentage. Comptez quatre emplacements pour un casque et une souris.

Smooth identifie les épingles par le nom de l’exécutable. Pour une mise à jour, quittez le widget et remplacez le fichier sans le renommer. Pour le lancer à l’ouverture de session, ajoutez un raccourci dans `shell:startup`.

## Lire les niveaux de batterie

Survolez une icône pour voir le nom de l’appareil et son niveau de charge. Le casque apparaît en violet, la souris en turquoise. Les autres appareils utilisent un symbole de batterie.

| Couleur | État de l’appareil |
| --- | --- |
| Vert | En charge |
| Rouge | 20 % ou moins, hors charge |
| Gris | En veille, déconnecté ou dernière mesure connue |

Un clic droit sur une icône permet de changer de **Langue** ou de quitter le widget. Par défaut, le widget utilise le français si Windows est en français et l’anglais dans les autres cas. Les appareils suivent l’ordre de BatteryHub.

## Une icône manque ?

Vérifiez d’abord que BatteryHub détecte l’appareil. Toutes les trois secondes, SmoothBattery consulte son fichier local `WirelessBattery\status.json`. Si le fichier disparaît ou reste inchangé pendant 15 minutes, le widget masque les icônes.

Si BatteryHub actualise bien les données, ouvrez `%LOCALAPPDATA%\SmoothBattery\status.txt`. La mention `4/4` indique que les quatre icônes sont enregistrées. Si elles restent invisibles, vérifiez les épingles dans Smooth.

## Compilation

Lancez `build.cmd` à la racine du dépôt. Le script utilise le compilateur .NET Framework intégré à Windows 11. Versions testées avec Smooth 0.6.0 et BatteryHub 1.1.5.

La démo utilise des mesures fictives et des éléments d’interface rendus par Smooth et SmoothBattery.
