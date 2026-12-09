using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I114_pc51guf_Couteau_Suisse
{
    internal class Program
    {
        /// <summary>
        /// Programme principale
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            string user;                //phrase qui sera transformé en morse
            string choix;               //choix de l'outil
            string phraseTransforme;    //phrase en morse

            //boucle pour continuer d'utiliser l'app
            do
            {
                //écrire le titre et les choix
                Console.WriteLine("\n==========Couteau_Suisse==========");
                Console.WriteLine("1. Transformer une phrase en morse.");
                Console.WriteLine("2. Transformer un chiffre d'une base à une autre.");
                Console.WriteLine("3. Stéganographie.");
                Console.Write("Votre choix: ");

                //récuperer le choix
                choix = TryToParse(Console.ReadLine());

                //envoyer au bon endroit suivant le choix
                switch (choix)
                {
                    case "1":
                        //demande à l'utilisateur la phrase qu'il veut transformer
                        Console.WriteLine("Veuillez écrire une phrase pour la transformer en morse. Tout caractère qui n'est pas un nombre ou une lettre sans accents (ou autres truc spécial, ex: ç) deviendra un '?'");

                        //lire réponse
                        user = Console.ReadLine();

                        //transformer la phrase
                        phraseTransforme = TransformerMorse(user.ToUpper());

                        //écrire la phrase transformer
                        Console.WriteLine($"{phraseTransforme}");
                        break;
                    case "2":
                        //écrire le titre et les choix
                        Console.WriteLine("==========Choix des bases==========");
                        Console.WriteLine("1. Décimal à Binaire.");
                        Console.WriteLine("2. Décimal à Octal.");
                        Console.WriteLine("3. Octal à Binaire.");
                        Console.WriteLine("4. Octal à Décimal.");
                        Console.WriteLine("5. Binaire à Octal.");
                        Console.WriteLine("6. Binaire à Décimal.");
                        Console.Write("Votre choix: ");

                        //écrire le résultat
                        Console.WriteLine(ChangerBase());
                        break;
                    case "3":
                        //écrire le titre et les choix
                        Console.WriteLine("==========Choix des bases==========");
                        Console.WriteLine("1. Encoder (Cacher un message).");
                        Console.WriteLine("2. Décoder (Extraire un message caché).");
                        Console.Write("Votre choix: ");

                        //lancer le steganographe
                        Steganographie();
                        break;
                    default:
                        //informer l'utilisateur que la valeur est invalide
                        Console.WriteLine("Valeur invalide, veuillez réessayer");
                        break;
                }

            } while (true);
        }

        /// <summary>
        /// Transforme une phrase choisi par l'utilisateur en morse
        /// </summary>
        /// <param name="valueUser">phrase que l'utilisateur veut transformer en morse</param>
        /// <returns>Une phrase transformé en morse</returns>
        static string TransformerMorse(string valueUser)
        {
            string phrase = "";         //phrase transformé

            //regarder chque lettre de la phrase
            foreach (char letter in valueUser)
            {
                //écrire la lettre en morse
                switch (letter)
                {
                    case 'A':
                        phrase += ".-";
                        break;
                    case 'B':
                        phrase += "-...";
                        break;
                    case 'C':
                        phrase += "-.-.";
                        break;
                    case 'D':
                        phrase += "-..";
                        break;
                    case 'E':
                        phrase += ".";
                        break;
                    case 'F':
                        phrase += "..-.";
                        break;
                    case 'G':
                        phrase += "--.";
                        break;
                    case 'H':
                        phrase += "....";
                        break;
                    case 'I':
                        phrase += "..";
                        break;
                    case 'J':
                        phrase += ".---";
                        break;
                    case 'K':
                        phrase += "-.-";
                        break;
                    case 'L':
                        phrase += ".-..";
                        break;
                    case 'M':
                        phrase += "--";
                        break;
                    case 'N':
                        phrase += "-.";
                        break;
                    case 'O':
                        phrase += "---";
                        break;
                    case 'P':
                        phrase += ".--.";
                        break;
                    case 'Q':
                        phrase += "--.-";
                        break;
                    case 'R':
                        phrase += ".-.";
                        break;
                    case 'S':
                        phrase += "...";
                        break;
                    case 'T':
                        phrase += "-";
                        break;
                    case 'U':
                        phrase += "..-";
                        break;
                    case 'V':
                        phrase += "...-";
                        break;
                    case 'W':
                        phrase += ".--";
                        break;
                    case 'X':
                        phrase += "-..-";
                        break;
                    case 'Y':
                        phrase += "-.--";
                        break;
                    case 'Z':
                        phrase += "--..";
                        break;
                    case '0':
                        phrase += "-----";
                        break;
                    case '1':
                        phrase += ".----";
                        break;
                    case '2':
                        phrase += "..---";
                        break;
                    case '3':
                        phrase += "...--";
                        break;
                    case '4':
                        phrase += "....-";
                        break;
                    case '5':
                        phrase += ".....";
                        break;
                    case '6':
                        phrase += "-....";
                        break;
                    case '7':
                        phrase += "--...";
                        break;
                    case '8':
                        phrase += "---..";
                        break;
                    case '9':
                        phrase += "----.";
                        break;
                    case ' ':
                        phrase += "/";
                        break;
                    default:
                        phrase += "?";
                        break;
                }

                //séparation des lettres
                phrase += " ";
            }

            //si aucune phrase n'a été donne informer l'utilisateur qu'il y a une erreur
            if (phrase == "")
            {
                phrase = "Valeur invalide, veuillez réessayer.";
            }

            //retourner la phrase en morse
            return phrase;
        }

        /// <summary>
        /// Transforme un nombre d'une base (10, 8, 2) en une autre base (10, 8, 2)
        /// </summary>
        /// <returns>Le nombre choisi par l'utilisateur transformer dans la base choisi</returns>
        public static string ChangerBase()
        {
            int valeuruser;         //valeur qui changera de base

            double valeurUserCalc;  //valeuruser modifier pour les calcul
            string apresDec = "";   //valeur après décimal -> autre
            double enDec = 0;       //valeur après autre -> décimal

            int puissance = 0;      //valuer de la puissance

            int truevaleur;         //valeur qui n'est pas en ASCII

            string resultat;        //resultat à rendre

            //prendre le choix de l'utilisateur
            int choixuser = Convert.ToInt32(TryToParse(Console.ReadLine()));

            //regarde si le choix est valide et agis en conséquence
            if (choixuser <= 0 || choixuser >= 7)
            {
                return "Valeur invalide veuillez réessayer";
            }

            //demander une valuer à l'utilisateur
            Console.Write("Veuillez entrer une valeur dans la base choisi pour la changer dans l'autre base choisi:");

            //récupérer la valeur de l'utilisateur
            valeuruser = Convert.ToInt32(TryToParse(Console.ReadLine()));

            //vérifie que la valeur donnée est correct avec la base choisi
            foreach (char number in valeuruser.ToString())
            {
                truevaleur = number - '0';

                if (truevaleur >= (choixuser == 3 || choixuser == 4 ? 8 : (choixuser == 5 || choixuser == 6 ? 2 : 10)))
                {
                    return "Valeur invalide, Veuillez réessayer.";
                }
            }

            //prépare la valeur utilisateur qui pourra etre modifié
            valeurUserCalc = valeuruser;

            //envoyer vers la bonne conversion de bases
            switch (choixuser)
            {
                case 1:// 10 -> 2
                    //calcul
                    while (valeurUserCalc > 0)
                    {
                        apresDec += valeurUserCalc % 2;
                        valeurUserCalc = (valeurUserCalc - (valeurUserCalc % 2)) / 2;
                    }

                    //retourner reponse correct
                    resultat = String.Concat(apresDec.Reverse());
                    return resultat;
                case 2:// 10 -> 8
                    //calcul
                    while (valeurUserCalc > 0)
                    {
                        apresDec += valeurUserCalc % 8;
                        valeurUserCalc = (valeurUserCalc - (valeurUserCalc % 8)) / 8;
                    }
                    //retourner reponse correct
                    resultat = String.Concat(apresDec.Reverse());
                    return resultat;
                case 3:// 8  -> 2
                    //calcul
                    foreach (int number in valeurUserCalc.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        enDec += truevaleur * Math.Pow(8, puissance);
                        puissance++;
                    }
                    //préparer suite calcul
                    valeurUserCalc = enDec;

                    //calcul
                    while (valeurUserCalc > 0)
                    {
                        apresDec += valeurUserCalc % 2;
                        valeurUserCalc = (valeurUserCalc - (valeurUserCalc % 2)) / 2;
                    }
                    //retourner reponse correct
                    resultat = String.Concat(apresDec.Reverse());
                    return resultat;
                case 4:// 8  -> 10
                    //calcul
                    foreach (int number in valeuruser.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        enDec += truevaleur * Math.Pow(8, puissance);
                        puissance++;
                    }
                    //retourner reponse correct
                    return enDec.ToString();
                case 5:// 2  -> 8
                    //calcul
                    foreach (int number in valeurUserCalc.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        enDec += truevaleur * Math.Pow(2, puissance);

                        puissance++;
                    }
                    //préparer suite calcul
                    valeurUserCalc = enDec;

                    //calcul
                    while (valeurUserCalc > 0)
                    {
                        apresDec += valeurUserCalc % 8;
                        valeurUserCalc = (valeurUserCalc - (valeurUserCalc % 8)) / 8;
                    }
                    //retourner reponse correct
                    resultat = String.Concat(apresDec.Reverse());
                    return resultat;
                case 6:// 2  -> 10
                    //calcul
                    foreach (int number in valeuruser.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        enDec += truevaleur * Math.Pow(2, puissance);
                        puissance++;
                    }
                    //retourner reponse correct
                    return enDec.ToString();
                default:
                    //retourner un message d'erreur si le choix n'est pas une valeur correct
                    return "Valeur invalide veuillez réessayer";
            }
        }

        /// <summary>
        /// Cache un message secret dans un fichier stegano.txt dans "User\Document" ou decode un message secret dans un fichier txt dans "User\Document"
        /// </summary>
        public static void Steganographie()
        {
            string porteur;                 //message qui sera montré dans le fichier

            string message;                 //message avant de le cacher

            string messageCache = "";       //message après être caché

            string text;                    //texte à dechiffrer

            string dechiffre;               //message dechiffré

            string file;                    //fichier à lire

            string morse;                   //message en morse

            //récupérer le chemin de User\Document
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            //récupérer choix utilisateur
            int choixuser = Convert.ToInt32(TryToParse(Console.ReadLine()));

            //envoyer à l'endroit choisi
            switch (choixuser)
            {
                case 1:
                    //récupérer message porteur et message à cacher
                    Console.WriteLine("Texte porteur (ce que l'on verra) :");
                    porteur = Console.ReadLine();
                    Console.WriteLine("Message secret à cacher (A-Z et espace) :");
                    message = Console.ReadLine();

                    //si le message porteur est trop petit mettre un message d'erreur
                    if (porteur.Length < message.Length)
                    {
                        Console.WriteLine("Le texte porteur est trop court, veuillez réessayer");
                    } 
                    else
                    {
                        morse = TransformerMorse(message.ToUpper());

                        messageCache = MorseSecret(morse) + porteur;

                        using (StreamWriter outputFile = new StreamWriter(Path.Combine(path, "stegano.txt")))
                        {
                            outputFile.WriteLine(messageCache);
                        }

                        Console.WriteLine("Le texte avec stéganographie a été sauvegardé dans le fichier stegano.txt");
                        Console.WriteLine(path);
                    }
                        break;
                case 2:
                    Console.WriteLine("Après avoir mis le fichier dans le bon dossier, insérer le nom du fichier:");

                    file = Console.ReadLine();

                    StreamReader reader = new StreamReader(Path.Combine(path, file));

                    text = reader.ReadToEnd();

                    dechiffre = FormerPhrase(Decoder(text));

                    Console.WriteLine(dechiffre);

                    break;
                default:
                    Console.WriteLine("Valeur invalide, veuillez réessayer");
                    break;
            }
        }

        /// <summary>
        /// Transforme le morse normal en morse caché
        /// </summary>
        /// <param name="morse">message à cacher en morse</param>
        /// <returns>message caché</returns>
        public static string MorseSecret(string morse)
        {
            string phrase = "";

            foreach (char letter in morse)
            {
                switch (letter)
                {
                    case '.':
                        phrase += "\u200B";
                        break;
                    case '-':
                        phrase += "\u200C";
                        break;
                    case ' ':
                        phrase += "\u200D";
                        break;
                    case '/':
                        phrase += "\u2060";
                        break;
                    default:
                        phrase += "";
                        break;
                }
            }

            return phrase;
        }

        /// <summary>
        /// Transforme le morse caché en morse normal
        /// </summary>
        /// <param name="morse">message caché</param>
        /// <returns>le message caché en morse normal</returns>
        public static string Decoder(string morse)
        {
            string phrase = "";

            foreach (char letter in morse)
            {
                switch (letter)
                {
                    case '\u200B':
                        phrase += ".";
                        break;
                    case '\u200C':
                        phrase += "-";
                        break;
                    case '\u200D':
                        phrase += " ";
                        break;
                    case '\u2060':
                        phrase += "/";
                        break;
                    default:
                        phrase += "";
                        break;
                }
            }

            return phrase;
        }

        /// <summary>
        /// Transforme un message en morse en un message en lettres majuscules
        /// </summary>
        /// <param name="valueUser">message en morse</param>
        /// <returns>La phrase parfaitement reconstitué</returns>
        static string FormerPhrase(string valueUser)
        {
            string phrase = "";
            string phrasetrad = "";

            foreach (char letter in valueUser)
            {
                switch (letter)
                {
                    case ' ':
                        phrasetrad += Demorser(phrase);
                        phrase = "";
                        break;
                    case '/':
                        phrasetrad += " ";
                        phrase = "";
                        break;
                    default:
                        phrase += letter;
                        break;
                }
            }

            phrasetrad += Demorser(phrase);
            phrase = "";

            if (phrasetrad == "")
            {
                phrasetrad = "Valeur vide, rien n'est caché.";
            }

            return phrasetrad;
        }

        /// <summary>
        /// transforme le morse en lettres
        /// </summary>
        /// <param name="valueUser">partie du message en morse</param>
        /// <returns>la partie du message choisi en lettres</returns>
        static string Demorser(string valueUser)
        {
            string mot = "";

            switch (valueUser)
            {
                case ".-":
                    mot += "A";
                    break;
                case "-...":
                    mot += "B";
                    break;
                case "-.-.":
                    mot += "C";
                    break;
                case "-..":
                    mot += "D";
                    break;
                case ".":
                    mot += "E";
                    break;
                case "..-.":
                    mot += "F";
                    break;
                case "--.":
                    mot += "G";
                    break;
                case "....":
                    mot += "H";
                    break;
                case "..":
                    mot += "I";
                    break;
                case ".---":
                    mot += "J";
                    break;
                case "-.-":
                    mot += "K";
                    break;
                case ".-..":
                    mot += "L";
                    break;
                case "--":
                    mot += "M";
                    break;
                case "-.":
                    mot += "N";
                    break;
                case "---":
                    mot += "O";
                    break;
                case ".--.":
                    mot += "P";
                    break;
                case "--.-":
                    mot += "Q";
                    break;
                case ".-.":
                    mot += "R";
                    break;
                case "...":
                    mot += "S";
                    break;
                case "-":
                    mot += "T";
                    break;
                case "..-":
                    mot += "U";
                    break;
                case "...-":
                    mot += "V";
                    break;
                case ".--":
                    mot += "W";
                    break;
                case "-..-":
                    mot += "X";
                    break;
                case "-.--":
                    mot += "Y";
                    break;
                case "--..":
                    mot += "Z";
                    break;
                case "/":
                    mot += " ";
                    break;
                default:
                    mot += "";
                    break;
            }

            return mot;
        }

        /// <summary>
        /// vérifie que l'utilisateur à mis un chiffre et non un texte
        /// </summary>
        /// <param name="user">valeur de l'utilisateur</param>
        /// <returns>-1 si ce n'est pas un nombre sinon le nombre choisis par l'utilisateur</returns>
        public static string TryToParse(string user)
        {
            int nombre;      //Variable entière pour comparer à la valeur donné par l'utilisateur

            //Essaye de déplacer la valeur donnée par l'utilisateur dans un entier
            bool nbr = Int32.TryParse(user, out nombre);

            //Si la valeur donné par l'utilisateur n'est pas un entier la valeur est mise à -1 pour qu'il n'y aie pas de message d'erreur
            if (!nbr)
            {
                user = "-1";
            }

            //Retourne la valeur
            return user;
        }
    }
}
