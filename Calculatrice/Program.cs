// See https://aka.ms/new-console-template for more information


using Calculatrice.Interfaces;
using Calculatrice.Operations;
using Calculatrice.Services;

Console.WriteLine("Entrez les éléments à calculer");

string operation = Console.ReadLine();

if (Helper.DivisionParZero(operation))
{
    Console.WriteLine("Erreur* ");
    return;
}


operation = Helper.RemplacementOperateurEtEspace(operation);
List<string> ResultatOperation = Helper.SegmentationDuText(operation);

Services calcul = new Services();
ResultatOperation = calcul.EffectuerLeCalculsDesPriorites(ResultatOperation);


double Resultat = double.Parse(ResultatOperation[0]);

for(int i=1; i < ResultatOperation.Count-1; i++)
{   
    if(i % 2 !=0)
        Resultat = calcul.CalculEnFonctionDesOperateurs(Resultat, ResultatOperation[i], double.Parse(ResultatOperation[i + 1]));
}


Console.WriteLine("Resultat :" + Resultat);
