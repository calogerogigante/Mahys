using System;
using System.Collections.Generic;

namespace Mahys.Core
{
    /// <summary>Un point du profil : une adresse trouvée, ses valeurs, son accès et sa description.</summary>
    public sealed class ProfilePoint
    {
        public ushort Address { get; set; }

        /// <summary>Les valeurs lues au moment du scan (plusieurs si la forme lit plusieurs points).</summary>
        public ushort[] Values { get; set; }

        /// <summary>"r" (lecture seule) ou plus tard "rw" (lecture/écriture).</summary>
        public string Access { get; set; }

        /// <summary>Ce que représente l'adresse (ex. "tension phase L1"), à remplir à la main.</summary>
        public string Description { get; set; }

        public ProfilePoint()
        {
            Values = new ushort[0];
            Access = "r";
            Description = "";
        }
    }

    /// <summary>Une forme de lecture du profil, avec les points qui ont répondu.</summary>
    public sealed class ProfileRead
    {
        public ReadForm Form { get; set; }

        public List<ProfilePoint> Points { get; private set; }

        public ProfileRead(ReadForm form)
        {
            Form = form;
            Points = new List<ProfilePoint>();
        }
    }

    /// <summary>
    /// Le contenu d'un fichier de profil : l'appareil, sa connexion, les infos du scan,
    /// les formes de lecture avec leurs points, et les anomalies rencontrées.
    /// </summary>
    public sealed class ScanProfile
    {
        public DeviceInfo Device { get; set; }

        /// <summary>Les plages scannées (triées, sans chevauchement ni contact).</summary>
        public ScanRangeSet Ranges { get; set; }

        public DateTime ScanDate { get; set; }

        public List<ProfileRead> Reads { get; private set; }

        public List<ProbeResult> Anomalies { get; private set; }

        public ScanProfile()
        {
            Device = new DeviceInfo();
            Ranges = new ScanRangeSet(new[] { new ScanRange(0, 0) });
            Reads = new List<ProfileRead>();
            Anomalies = new List<ProbeResult>();
        }
    }
}
