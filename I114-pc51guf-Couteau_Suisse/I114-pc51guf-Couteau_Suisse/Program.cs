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
        /////////////////Déclaration variables
        

        static void Main(string[] args)
        {
            string user;
            string choix;
            string phraseTransforme;

            do
            {
                Console.WriteLine("\n==========Couteau_Suisse==========");
                Console.WriteLine("1. Transformer une phrase en morse.");
                Console.WriteLine("2. Transformer un chiffre d'une base à une autre.");
                Console.WriteLine("3. Stéganographie.");
                Console.Write("Votre choix: ");

                choix = TryToParse(Console.ReadLine());

                switch (choix)
                {
                    case "1":
                        Console.WriteLine("Veuillez écrire une phrase pour la transformer en morse. Tout caractère qui n'est pas un nombre ou une lettre sans accents (ou autres truc spécial, ex: ç) deviendra un '?'");
                        user = Console.ReadLine();
                        phraseTransforme = TransformerMorse(user.ToUpper());
                        Console.WriteLine($"{phraseTransforme}");
                        break;
                    case "2":
                        Console.WriteLine("==========Choix des bases==========");
                        Console.WriteLine("1. Décimal à Binaire.");
                        Console.WriteLine("2. Décimal à Octal.");
                        Console.WriteLine("3. Octal à Binaire.");
                        Console.WriteLine("4. Octal à Décimal.");
                        Console.WriteLine("5. Binaire à Octal.");
                        Console.WriteLine("6. Binaire à Décimal.");
                        Console.Write("Votre choix: ");
                        Console.WriteLine(ChangerBase());
                        break;
                    case "3":
                        Console.WriteLine("==========Choix des bases==========");
                        Console.WriteLine("1. Encoder (Cacher un message).");
                        Console.WriteLine("2. Décoder (Extraire un message caché).");
                        Console.Write("Votre choix: ");
                        Steganographie();
                        break;
                    default:
                        Console.WriteLine("Valeur invalide, veuillez réessayer");
                        break;
                }

            } while (true);
        }

        static string TransformerMorse(string valueUser)
        {
            string phrase = "";

            foreach (char letter in valueUser)
            {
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

                phrase += " ";
            }

            if (phrase == "")
            {
                phrase = "Valeur invalide, veuillez réessayer.";
            }

            return phrase;
        }

        public static string ChangerBase()
        {
            int valeuruser;

            double var1;
            string var2 = "";
            double var3 = 0;

            int i = 0;

            int truevaleur;

            string resultat;

            int choixuser = Convert.ToInt32(TryToParse(Console.ReadLine()));

            if (choixuser <= 0 || choixuser >= 7)
            {
                return "Valeur invalide veuillez réessayer";
            }

            Console.Write("Veuillez entrer une valeur dans la base choisi pour la changer dans l'autre base choisi:");

            valeuruser = Convert.ToInt32(TryToParse(Console.ReadLine()));

            foreach (char number in valeuruser.ToString())
            {
                truevaleur = number - '0';

                if (truevaleur >= (choixuser == 3 || choixuser == 4 ? 8 : (choixuser == 5 || choixuser == 6 ? 2 : 10)))
                {
                    return "Valeur invalide, Veuillez réessayer.";
                }
            }

            var1 = valeuruser;

            switch (choixuser)
            {

                case 1:// 10 -> 2
                    while (var1 > 0)
                    {
                        var2 += var1 % 2;
                        var1 = (var1 - (var1 % 2)) / 2;
                    }
                    resultat = String.Concat(var2.Reverse());
                    return resultat;
                case 2:// 10 -> 8
                    while (var1 > 0)
                    {
                        var2 += var1 % 8;
                        var1 = (var1 - (var1 % 8)) / 8;
                    }
                    resultat = String.Concat(var2.Reverse());
                    return resultat;
                case 3:// 8  -> 2
                    foreach (int number in var1.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        var3 += truevaleur * Math.Pow(8, i);
                        i++;
                    }
                    var1 = var3;
                    while (var1 > 0)
                    {
                        var2 += var1 % 2;
                        var1 = (var1 - (var1 % 2)) / 2;
                    }
                    resultat = String.Concat(var2.Reverse());
                    return resultat;
                case 4:// 8  -> 10
                    foreach (int number in valeuruser.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        var3 += truevaleur * Math.Pow(8, i);
                        i++;
                    }
                    return var3.ToString();
                case 5:// 2  -> 8
                    foreach (int number in var1.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        var3 += truevaleur * Math.Pow(2, i);

                        i++;
                    }
                    var1 = var3;
                    while (var1 > 0)
                    {
                        var2 += var1 % 8;
                        var1 = (var1 - (var1 % 8)) / 8;
                    }
                    resultat = String.Concat(var2.Reverse());
                    return resultat;
                case 6:// 2  -> 10
                    foreach (int number in valeuruser.ToString().Reverse())
                    {
                        truevaleur = number - '0';

                        var3 += truevaleur * Math.Pow(2, i);
                        i++;
                    }
                    return var3.ToString();
                default:
                    return "Valeur invalide veuillez réessayer";
            }
        }

        public static void Steganographie()
        {
            string porteur;

            string message;

            string messageCache = "";

            string text;

            string dechiffre;

            string file;

            string morse;

            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            int choixuser = Convert.ToInt32(TryToParse(Console.ReadLine()));

            switch (choixuser)
            {
                case 1:
                    Console.WriteLine("Texte porteur (ce que l'on verra) :");
                    porteur = Console.ReadLine();
                    Console.WriteLine("Message secret à cacher (A-Z et espace) :");
                    message = Console.ReadLine();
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
