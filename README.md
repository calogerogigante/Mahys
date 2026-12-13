<h1>
  <img src="docs/images/mahys-logo.png" alt="Logo de Mahys" width="80" align="left">
  Mahys
</h1>

<p>
  <a href="#english"><img src="docs/images/flag-gb.svg" alt="British flag" height="16"></a> <a href="#english">English</a>
  &nbsp;·&nbsp;
  <a href="#français"><img src="docs/images/flag-fr.svg" alt="Drapeau français" height="16"></a> <a href="#français">Français</a>
</p>

## English

**Mahys** (*Modbus Adresses HYper Scanner*) is a Windows tool for exploring a **Modbus RTU** device (RS-485 or RS-232 serial link). It scans a range of addresses with every read form, records which addresses answer, interprets the values, saves the result as an **XML profile**, then reads that profile back from the device (or from another unit of the same model) and lets you write values to it.

<p align="center">
  <img src="docs/images/mahys-scan.png" alt="Mahys Scan tab" width="800"><br>
  <em>The Scan tab: the tables fill up while the scan runs (here against FakeSlave, the bundled test device).</em>
</p>

### What it is for

Do you have a Modbus device whose register map is incomplete, missing or doubtful? Mahys queries it address by address, with the different read forms, and shows what answers, with the values read in every interpretation (signed or unsigned integer, 32- or 64-bit float, binary). You then keep what interests you in a reusable XML profile.

### The four tabs

- **Scan a device**: one or several address ranges, and the read forms to try: FC01, FC02, FC03 and FC04, plus FC03 and FC04 reading 2 or 4 registers at a time (32- and 64-bit values). Results appear live, one table per read form. The word order (high or low word first) can be changed at any time: it only affects the display.
- **Create a report**: tick the addresses to keep, choose for each one the interpretation (unsigned, signed, Float 32, Float 64, binary, bit) and the word order, add a description, and the brand and model of the device. One button applies the same interpretation to all ticked rows at once. The result is saved as XML.
- **Read a device**: open a profile, Mahys reads all its points back from the device and shows the value read next to the value stored in the profile. The read can be single or repeated every N seconds.
- **Write to a device**: for writable points (FC01 and FC03), type a new value; its format is strictly checked, a confirmation can be requested before each write, then the value is read back from the device to verify it.

<p align="center">
  <img src="docs/images/mahys-read.png" alt="Mahys Read tab" width="800"><br>
  <em>The Read tab: reading back a profile from a Horstmann Compass B 2.0 (demo mode).</em>
</p>

The interface is available in **French and English** (*Language* menu, applied immediately), and the table colors can be customized (*View* menu).

### Wiring

A USB–RS-485 adapter connects the PC to the device: A+ to A+, B− to B−.

<p align="center">
  <img src="docs/images/mahys-wiring.png" alt="Wiring diagram: laptop, USB-RS485 adapter, PLC" width="700">
</p>

The A/B labels vary between manufacturers: if nothing answers, try swapping the two wires.

### Communication settings

Baud rate, parity, data bits, stop bits and slave ID must match the device. Two more settings complete the list:

- **Pause**: the delay (in ms) observed before each request. Some devices lose a request sent too soon after a response; 30 ms is a good starting value. If the device copes, lowering it to 20 or 10 ms speeds the scan up: every 10 ms of pause adds about 11 minutes per read form to a full 0 to 65,535 scan.
- **Timeout** (response delay): the maximum time to wait for a response before counting it as missing (500 ms by default).

Both values are saved in the XML profile.

### Quick start

1. Download the zip file of the latest version from the [Releases](https://github.com/calogerogigante/Mahys/releases) page and unzip it anywhere: there is nothing to install.
2. Run `Mahys.App.exe`. It needs the .NET Framework 4.8.1, which comes with recent versions of Windows and can otherwise be installed from Microsoft's website.
3. Choose the COM port (the list shows the description given by Windows, for example "USB-SERIAL CH340"), set up the communication, then start the scan.

### Trying it without a device

The repository contains `Mahys.FakeSlave`, a fake Modbus RTU device with a known register map. With two USB-RS485 adapters wired A to A and B to B, it runs on one port while Mahys scans the other.

### Current limits

- Modbus RTU (serial link) only: Modbus TCP is planned for a future version.
- A full scan of the address space (0 to 65,535) with several read forms can take a long time: start with a reasonable range.

### Project layout

| Project | Role |
| --- | --- |
| `Mahys.Core` | The scanning, reading, writing and profile logic, with no user interface. |
| `Mahys.App` | The Windows application (WinForms). |
| `Mahys.Cli` | A console test bench: it prints `[OK]` or `[KO]` for each check. |
| `Mahys.FakeSlave` | The fake Modbus RTU device used as the reference for the checks. |

### Building

- Visual Studio 2022, .NET Framework 4.8.1.
- NuGet packages restore automatically: [NModbus](https://github.com/NModbus/NModbus) 3.0.81 and NModbus.Serial.
- For the console bench, two USB-RS485 adapters wired A to A and B to B: the fake device runs on one port, the scanner on the other.

### Transparency about AI use

This project was developed with significant help from Claude, Anthropic's AI. It is not a project generated in one go by an agent: starting from an unfinished first prototype, the application was rebuilt step by step in dialogue with the AI. Claude proposed much of the code; the author defined the features, directed every step, applied, tested on real devices, fixed and assembled everything. The text of this README, which describes the features, was also written by Claude.

### License

[MIT](LICENSE) © Calogero GIGANTE

## Français

**Mahys** (*Modbus Adresses HYper Scanner*) est un outil Windows pour explorer un appareil **Modbus RTU** (liaison série RS-485 ou RS-232). Il scanne une plage d'adresses avec toutes les formes de lecture, note celles qui répondent, interprète les valeurs, enregistre le résultat dans un **profil XML**, puis relit ce profil sur l'appareil (ou sur un autre exemplaire du même modèle) et permet d'y écrire des valeurs.

<p align="center">
  <img src="docs/images/mahys-scan.png" alt="Onglet Scan de Mahys" width="800"><br>
  <em>L'onglet Scan : les tableaux se remplissent pendant le scan (ici sur FakeSlave, l'appareil de test fourni).</em>
</p>

### À quoi ça sert

Vous avez un appareil Modbus dont la carte de registres est incomplète, absente ou douteuse ? Mahys l'interroge adresse par adresse, avec les différentes formes de lecture, et vous montre ce qui répond, avec les valeurs lues sous toutes leurs interprétations (entier signé ou non, flottant 32 ou 64 bits, binaire). Vous gardez ensuite ce qui vous intéresse dans un profil XML réutilisable.

### Les quatre onglets

- **Scan** (Scanner un appareil) : une ou plusieurs plages d'adresses, et les formes de lecture à essayer : FC01, FC02, FC03 et FC04, ainsi que FC03 et FC04 en lisant 2 ou 4 registres à la fois (valeurs sur 32 et 64 bits). Les résultats apparaissent en direct, un tableau par forme de lecture. L'ordre des mots (poids fort ou faible d'abord) se change à tout moment : il n'agit que sur l'affichage.
- **Create a report** (Créer un rapport) : cochez les adresses à garder, choisissez pour chacune l'interprétation (non signé, signé, Float 32, Float 64, binaire, bit) et l'ordre des mots, ajoutez une description, la marque et le modèle de l'appareil. Un bouton permet d'appliquer d'un coup la même interprétation à toutes les lignes cochées. Le résultat s'enregistre en XML.
- **Read a device** (Lire un appareil) : ouvrez un profil, Mahys relit tous ses points sur l'appareil et affiche côte à côte la valeur lue et la valeur du profil. La lecture peut être unique ou répétée toutes les N secondes.
- **Write to a device** (Écrire dans un appareil) : pour les points inscriptibles (FC01 et FC03), saisissez une nouvelle valeur ; son format est contrôlé strictement, une confirmation peut être demandée avant chaque écriture, puis la valeur est relue dans l'appareil pour vérifier.

<p align="center">
  <img src="docs/images/mahys-read.png" alt="Onglet Read de Mahys" width="800"><br>
  <em>L'onglet Read : relecture d'un profil sur un Horstmann Compass B 2.0 (mode démo).</em>
</p>

L'interface existe en **français et en anglais** (menu *Language*, changement immédiat), et les couleurs des tableaux sont personnalisables (menu *View*).

### Branchement

Un adaptateur USB–RS-485 relie le PC à l'appareil : A+ sur A+, B− sur B−.

<p align="center">
  <img src="docs/images/mahys-wiring.png" alt="Schéma de câblage : PC portable, adaptateur USB-RS485, automate" width="700">
</p>

Les repères A/B varient selon les fabricants : si rien ne répond, essayez d'inverser les deux fils.

### Les réglages de communication

Vitesse, parité, bits de données, bits d'arrêt et numéro d'esclave doivent être ceux de l'appareil. Deux réglages complètent la liste :

- **Pause** : le délai (en ms) observé avant chaque requête. Certains appareils perdent une requête envoyée trop vite après une réponse ; 30 ms est une bonne valeur de départ. Si l'appareil le supporte, descendre à 20 ou 10 ms accélère le scan : chaque tranche de 10 ms de pause ajoute environ 11 minutes par forme de lecture à un scan complet de 0 à 65 535.
- **Timeout** (délai de réponse) : le temps maximal d'attente d'une réponse avant de la compter comme absente (500 ms par défaut).

Ces deux valeurs sont enregistrées dans le profil XML.

### Démarrage rapide

1. Téléchargez le fichier zip de la dernière version dans la page [Releases](https://github.com/calogerogigante/Mahys/releases) et décompressez-le où vous voulez : il n'y a rien à installer.
2. Lancez `Mahys.App.exe`. Il faut le .NET Framework 4.8.1, présent sur les Windows récents et installable depuis le site de Microsoft sinon.
3. Choisissez le port COM (la liste affiche la description donnée par Windows, par exemple « USB-SERIAL CH340 »), réglez la communication, puis lancez le scan.

### Essayer sans appareil

Le dépôt contient `Mahys.FakeSlave`, un faux appareil Modbus RTU dont la carte de registres est connue. Avec deux adaptateurs USB-RS485 câblés A sur A et B sur B, il tourne sur un port pendant que Mahys scanne l'autre.

### Limites actuelles

- Modbus RTU (liaison série) uniquement : le Modbus TCP est prévu pour une prochaine version.
- Un scan complet de l'espace d'adresses (0 à 65 535) avec plusieurs formes de lecture peut durer longtemps : commencez par une plage raisonnable.

### Organisation du projet

| Projet | Rôle |
| --- | --- |
| `Mahys.Core` | La logique de scan, de lecture, d'écriture et de profil, sans interface graphique. |
| `Mahys.App` | L'application Windows (WinForms). |
| `Mahys.Cli` | Un banc de test en console : il affiche `[OK]` ou `[KO]` pour chaque vérification. |
| `Mahys.FakeSlave` | Le faux appareil Modbus RTU qui sert de référence aux vérifications. |

### Compilation

- Visual Studio 2022, .NET Framework 4.8.1.
- Les paquets NuGet se restaurent automatiquement : [NModbus](https://github.com/NModbus/NModbus) 3.0.81 et NModbus.Serial.
- Pour le banc en console, deux adaptateurs USB-RS485 câblés A sur A et B sur B : le faux appareil tourne sur un port, le scanner sur l'autre.

### Transparence sur l'usage de l'IA

Ce projet a été développé avec l'aide importante de Claude, l'IA d'Anthropic. Il ne s'agit pas d'un projet généré d'un bloc par un agent : à partir d'un premier prototype inachevé, l'application a été reconstruite pas à pas, en dialogue avec l'IA. Claude a proposé une grande partie du code ; l'auteur a défini les fonctionnalités, dirigé chaque étape, appliqué, testé sur de vrais appareils, corrigé et assemblé le tout. Le texte de ce README, qui décrit les fonctionnalités, a lui aussi été rédigé par Claude.

### Licence

[MIT](LICENSE) © Calogero GIGANTE
