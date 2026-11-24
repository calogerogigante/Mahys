namespace Mahys.Core
{
    /// <summary>
    /// Ce qui s'est passé quand on a sondé une adresse Modbus.
    /// </summary>
    public enum ProbeOutcome
    {
        /// <summary>L'appareil a répondu avec une valeur : l'adresse existe.</summary>
        Ok,

        /// <summary>Exception 02 : l'appareil répond, mais cette adresse n'existe pas.</summary>
        IllegalAddress,

        /// <summary>Une autre exception Modbus (voir ExceptionCode).</summary>
        OtherException,

        /// <summary>Aucune réponse dans le délai imparti.</summary>
        NoResponse,

        /// <summary>Réponse qui arrive mais qui est abîmée (mauvais CRC).</summary>
        BadResponse
    }
}
