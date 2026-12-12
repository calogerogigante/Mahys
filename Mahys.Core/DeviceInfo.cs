namespace Mahys.Core
{
    /// <summary>
    /// Ce qui identifie l'appareil scanné, et comment on lui parle.
    /// Ces informations finissent dans l'en-tête du fichier XML de profil.
    /// Le nom du port COM n'y figure pas volontairement : il change d'un PC à l'autre.
    /// </summary>
    public sealed class DeviceInfo
    {
        /// <summary>Marque de l'appareil (ex. "Schneider").</summary>
        public string Brand { get; set; }

        /// <summary>Modèle de l'appareil (ex. "iEM3255").</summary>
        public string Model { get; set; }

        /// <summary>Numéro d'esclave Modbus (1..247).</summary>
        public byte SlaveId { get; set; }

        public int BaudRate { get; set; }

        /// <summary>Parité sous forme de texte : "None", "Even" ou "Odd".</summary>
        public string Parity { get; set; }

        public int DataBits { get; set; }

        /// <summary>Bits d'arrêt sous forme de texte : "One", "Two"...</summary>
        public string StopBits { get; set; }

        /// <summary>Pause (ms) avant chaque requête (0..1000).</summary>
        public int PauseMs { get; set; }

        /// <summary>Délai de réponse (ms) avant de compter une requête comme sans réponse (50..10000).</summary>
        public int TimeoutMs { get; set; }

        public DeviceInfo()
        {
            Brand = "";
            Model = "";
            SlaveId = 1;
            BaudRate = 38400;
            Parity = "None";
            DataBits = 8;
            StopBits = "One";
            PauseMs = 30;
            TimeoutMs = 500;
        }
    }
}
