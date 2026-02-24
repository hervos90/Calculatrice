using Calculatrice.Interfaces;
using Calculatrice.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Calculatrice.Services
{
    internal static class Helper
    {
        internal static string RemplacementOperateurEtEspace(string texteEntree)
        {
            string resultat = texteEntree.Replace(" ", "")
                                            .Replace("--", "+")
                                            .Replace("-+", "-")
                                            .Replace("+-", "-");
            return resultat;
        }


        internal static List<string> SegmentationDuText(string texteEntree)
        {
            string premierCaractere = string.Empty;
            if (texteEntree[0] == '-')
            {
                premierCaractere = "-";
                texteEntree = texteEntree.Substring(1);
            }
            string[] resultat = Regex.Split(texteEntree, @"([+\-*/^()])")
                                 .Where(x => !string.IsNullOrWhiteSpace(x))
                                 .Select(x => x.Trim())
                                 .ToArray();
            resultat[0] = premierCaractere + resultat[0];
            return resultat.ToList();
        }


        internal static bool DivisionParZero(string texteEntree)
        {
            if (texteEntree.Contains("/0")) return true;
            return false;
        }
    }
}
