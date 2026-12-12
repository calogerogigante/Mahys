using System;
using System.Collections.Generic;
using System.Management;
using System.Text.RegularExpressions;

namespace Mahys.App
{
    //################################################################################################
    // Une ligne de la liste des ports : le nom du port (COM14) et sa description (USB-SERIAL CH340).
    //################################################################################################
    internal sealed class PortItem
    {
        public string Name { get; private set; }
        public string Description { get; private set; }

        //################################################################################################
        public PortItem(string name, string description)
        {
            Name = name;
            Description = description ?? "";
        }

        //################################################################################################
        // Texte affiché dans la liste déroulante.
        public override string ToString()
        {
            return Description.Length == 0 ? Name : Name + " - " + Description;
        }

        //################################################################################################
        // Descriptions des ports, lues auprès de Windows (WMI), indexées par nom de port.
        // En cas de problème (WMI absent ou refusé), on renvoie une liste vide : le programme
        // fonctionne alors comme avant, avec les noms de ports seuls.
        public static Dictionary<string, string> ReadDescriptions()
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                    "SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%(COM%)'"))
                {
                    foreach (ManagementBaseObject item in searcher.Get())
                    {
                        string fullName = item["Name"] as string;
                        if (fullName == null)
                        {
                            continue;
                        }

                        // Exemple : "USB-SERIAL CH340 (COM14)"
                        Match match = Regex.Match(fullName, @"^(.*?)\s*\((COM\d+)\)\s*$");
                        if (match.Success)
                        {
                            result[match.Groups[2].Value] = match.Groups[1].Value;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // On ignore : pas de description, c'est tout.
            }
            return result;
        }
    }
}
