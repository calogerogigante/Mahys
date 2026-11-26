namespace Mahys.Core
{
    /// <summary>Ce qu'on a constaté sur un nouvel appareil pour un point du profil.</summary>
    public enum PointStatus
    {
        /// <summary>L'adresse répond (les valeurs peuvent être différentes de celles du profil).</summary>
        Responds,

        /// <summary>Exception 02 : l'adresse n'existe pas sur cet appareil.</summary>
        Missing,

        /// <summary>Silence, trame corrompue ou autre exception.</summary>
        Anomaly
    }

    /// <summary>
    /// Le contrôle d'un point du profil : ce que le profil attendait,
    /// et ce que l'appareil a répondu.
    /// </summary>
    public sealed class PointCheck
    {
        public ReadForm Form { get; private set; }

        /// <summary>Le point tel qu'il est dans le profil (adresse, valeurs d'origine, description).</summary>
        public ProfilePoint Expected { get; private set; }

        /// <summary>La réponse de l'appareil actuel.</summary>
        public ProbeResult Result { get; private set; }

        public PointStatus Status
        {
            get
            {
                switch (Result.Outcome)
                {
                    case ProbeOutcome.Ok:
                        return PointStatus.Responds;
                    case ProbeOutcome.IllegalAddress:
                        return PointStatus.Missing;
                    default:
                        return PointStatus.Anomaly;
                }
            }
        }

        public PointCheck(ReadForm form, ProfilePoint expected, ProbeResult result)
        {
            Form = form;
            Expected = expected;
            Result = result;
        }
    }
}
