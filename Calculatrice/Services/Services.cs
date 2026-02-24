using Calculatrice.Interfaces;
using Calculatrice.Operations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculatrice.Services
{
    public  class Services
    {
        internal List<string> EffectuerLeCalculsDesPriorites(List<string> texteEntree)
        {
            if (VerifierSiLoperationContientUnCaractere(texteEntree, "("))
            {
                int indexParentheseOuvrante = texteEntree.IndexOf("(");
                texteEntree = EffectuerLeCalculDesPriorites(texteEntree,
                                                double.Parse(texteEntree[indexParentheseOuvrante + 1]),
                                                double.Parse(texteEntree[indexParentheseOuvrante + 3]),
                                                texteEntree[indexParentheseOuvrante + 2],
                                                indexParentheseOuvrante+1);
                texteEntree.RemoveAt(indexParentheseOuvrante);
                texteEntree.RemoveAt(indexParentheseOuvrante + 1);
            }

            if (VerifierSiLoperationContientUnCaractere(texteEntree, "^"))
            {
                int indexOperateur = texteEntree.IndexOf("^");
                texteEntree = EffectuerLeCalculDesPriorites(texteEntree,
                                               double.Parse(texteEntree[indexOperateur - 1]),
                                               double.Parse(texteEntree[indexOperateur + 1]),
                                               texteEntree[indexOperateur],
                                               indexOperateur - 1);
            }

            if (VerifierSiLoperationContientUnCaractere(texteEntree, "*"))
            {
                int indexOperateur = texteEntree.IndexOf("*");
                texteEntree = EffectuerLeCalculDesPriorites(texteEntree,
                                               double.Parse(texteEntree[indexOperateur - 1]),
                                               double.Parse(texteEntree[indexOperateur + 1]),
                                               texteEntree[indexOperateur],
                                               indexOperateur - 1);
            }
            return texteEntree;
        }



        internal double CalculEnFonctionDesOperateurs(double a, string operateur, double b)
        {
            double resultat = 0;
            switch (operateur)
            {
                case "+":
                    IOperation result = new Addition();
                    resultat = result.Operation(a, b);
                    break;
                case "-":
                    IOperation resultSoustraction = new Soustraction();
                    resultat = resultSoustraction.Operation(a, b);
                    break;
                case "*":
                    IOperation resultMultiplication = new Multiplication();
                    resultat = resultMultiplication.Operation(a, b);
                    break;
                case "^":
                    IOperation resultPuissance = new Puissance();
                    resultat = resultPuissance.Operation(a, b);
                    break;
                default:
                    return resultat;
            }
            return resultat;
        }



        private  bool VerifierSiLoperationContientUnCaractere(List<string> texteEntree, string caractere)
        {
            if (texteEntree.Contains(caractere.ToString()))
                return true;
            return false;
        }


        private  List<string> EffectuerLeCalculDesPriorites(List<string> texteEntree, double premiereOperande, double deuxiemeOperante, string operateur, int indexResultat)
        {
            double resultatCalcul = 0;
            resultatCalcul = CalculEnFonctionDesOperateurs(premiereOperande,
                                                            operateur,
                                                            deuxiemeOperante);
            texteEntree[indexResultat] = resultatCalcul.ToString();
            texteEntree.RemoveRange(indexResultat + 1, 2);
            return texteEntree;
        }
    }
}

