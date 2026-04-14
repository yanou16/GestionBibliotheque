using System;

class Program
{
    static void Main()
    {
        Bibliotheque b = new Bibliotheque();
        bool run = true;

        while (run)
        {
            Console.Clear();
            Console.WriteLine("1 Ajouter");
            Console.WriteLine("2 Supprimer");
            Console.WriteLine("3 Rechercher");
            Console.WriteLine("4 Emprunter");
            Console.WriteLine("5 Retourner");
            Console.WriteLine("6 Afficher");
            Console.WriteLine("7 Quitter");

            var choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (choice)
            {
                case '1':
                    Console.Write("Titre: ");
                    string t1 = Console.ReadLine();
                    Console.Write("Auteur: ");
                    string a1 = Console.ReadLine();
                    b.AjouterLivre(new Livre(t1, a1));
                    break;

                case '2':
                    Console.Write("Titre: ");
                    b.SupprimerLivre(Console.ReadLine());
                    break;

                case '3':
                    Console.Write("Titre: ");
                    var l = b.RechercherLivre(Console.ReadLine());
                    if (l != null)
                        Console.WriteLine(l);
                    else
                        Console.WriteLine("introuvable");
                    break;

                case '4':
                    Console.Write("Titre: ");
                    string t2 = Console.ReadLine();
                    Console.Write("Nom: ");
                    string n = Console.ReadLine();
                    b.EmprunterLivre(t2, n);
                    break;

                case '5':
                    Console.Write("Titre: ");
                    b.RetournerLivre(Console.ReadLine());
                    break;

                case '6':
                    b.AfficherLivres();
                    break;

                case '7':
                    run = false;
                    break;
            }

            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
    }
}