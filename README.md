# Mahys

<p align="center">
  <img src="docs/images/mahys-old-gui.png" alt="Screenshot of the first Mahys prototype (v0.15, February 2025) / Capture d'écran du premier prototype de Mahys (v0.15, février 2025)" width="800">
</p>

<p align="center"><em>First prototype (v0.15, February 2025). The new interface will differ.<br>Premier prototype (v0.15, février 2025). La nouvelle interface sera différente.</em></p>

[![Project Status: WIP – Initial development is in progress, but there has not yet been a stable, usable release suitable for the public.](https://www.repostatus.org/badges/latest/wip.svg)](https://www.repostatus.org/#wip)

**English** · [Français](#français)

## English

**Mahys** (*Modbus Adresses HYper Scanner*) is a Windows tool that scans a Modbus RTU (serial) slave over an address range, using every read form, and records which addresses answer.

> **Work in progress.** The project is under active development and has no stable release yet. Things will change.

### What it does today

- Scans a range of addresses with function codes 01, 02, 03 and 04.
- Supports several read forms: a read form is a function plus the number of points read per request. Some devices refuse to read address 3001 alone, yet answer when 3001 and 3002 are read together, so each form is scanned separately.
- Tells apart an illegal address (exception 02), another exception, a silent device and a corrupted frame.
- Reports progress and can be stopped at any time without losing what was found.
- Writes the scan result to an XML device profile, and reads such a profile back.

### Planned

- A Windows (WinForms) interface, available in several languages, with a refresh-able COM port list and a REPORT tab.
- Rescanning another unit of the same device model from its XML profile.
- Descriptions for each address, and later writing a value to a register.
- Interpretation of values (32-bit, 64-bit, floats, word order).

### Project layout

| Project | Role |
| --- | --- |
| `Mahys.Core` | The scanning logic, with no user interface. |
| `Mahys.Cli` | A console test bench: it prints `[OK]` or `[KO]` for each check. |
| `Mahys.FakeSlave` | A fake Modbus RTU device with a known register map, used as the reference for the checks. |

### Building

- Visual Studio 2022, .NET Framework 4.8.1.
- NuGet packages restore automatically: [NModbus](https://github.com/NModbus/NModbus) 3.0.81 and NModbus.Serial.
- For the console bench, two USB-RS485 adapters wired A to A and B to B: the fake device runs on one port, the scanner on the other.

### License

[MIT](LICENSE) © Calogero GIGANTE

## Français

**Mahys** (*Modbus Adresses HYper Scanner*) est un outil Windows qui scanne un esclave Modbus RTU (liaison série) sur une plage d'adresses, avec toutes les formes de lecture, et note les adresses qui répondent.

> **Projet en cours de développement.** Il n'existe pas encore de version stable. Des choses vont changer.

### Ce qu'il fait aujourd'hui

- Scanne une plage d'adresses avec les fonctions 01, 02, 03 et 04.
- Gère plusieurs formes de lecture : une forme de lecture est une fonction plus le nombre de points lus par demande. Certains appareils refusent de lire l'adresse 3001 seule, mais répondent quand on lit 3001 et 3002 ensemble : chaque forme est donc scannée séparément.
- Distingue une adresse inexistante (exception 02), une autre exception, un appareil muet et une trame corrompue.
- Affiche sa progression et peut être arrêté à tout moment sans perdre ce qui a été trouvé.
- Écrit le résultat du scan dans un profil XML de l'appareil, et sait relire un tel profil.

### Prévu

- Une interface Windows (WinForms) disponible en plusieurs langues, avec une liste de ports COM rafraîchissable et un onglet REPORT.
- Re-scanner un autre exemplaire du même modèle d'appareil à partir de son profil XML.
- Une description pour chaque adresse, et plus tard l'écriture d'une valeur dans un registre.
- L'interprétation des valeurs (32 bits, 64 bits, flottants, ordre des mots).

### Organisation du projet

| Projet | Rôle |
| --- | --- |
| `Mahys.Core` | La logique de scan, sans interface graphique. |
| `Mahys.Cli` | Un banc de test en console : il affiche `[OK]` ou `[KO]` pour chaque vérification. |
| `Mahys.FakeSlave` | Un faux appareil Modbus RTU dont la carte de registres est connue, qui sert de référence aux vérifications. |

### Compilation

- Visual Studio 2022, .NET Framework 4.8.1.
- Les paquets NuGet se restaurent automatiquement : [NModbus](https://github.com/NModbus/NModbus) 3.0.81 et NModbus.Serial.
- Pour le banc en console, deux adaptateurs USB-RS485 câblés A sur A et B sur B : le faux appareil tourne sur un port, le scanner sur l'autre.

### Licence

[MIT](LICENSE) © Calogero GIGANTE
