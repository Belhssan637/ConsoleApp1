using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Net.Http;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Xml;




namespace ConsoleApp1
{
    class Program
    {
        public static async Task Main(string[] args)
        {



            Dictionary<string, string> sites = new Dictionary<string, string>();
            int n = 0;
            bool saisieValide = false;
            Console.Write("Donnez le nombre de sites que vous voulez telecharger: ");
            while (!saisieValide)
            {
                string saisie = Console.ReadLine();

                try
                {
                    n = Convert.ToInt32(saisie); // convert to int lance une exeption si saisie n'est pas un entier
                    saisieValide = true; 
                }
                catch 
                {
                    Console.WriteLine(" ");
                    Console.Write("Donnez le nombre de sites que vous voulez telecharger (entier): ");
                }
            }
            Console.WriteLine(" ");
            string nom; //nom du site
            string lien; // lien du site



            //remplissage du dictionnaire par les noms et liens des sites qu'on veut telecharger leur code html

           
            for (int i = 0; i < n; i++)
            {
                Console.Write("donner le nom du site num°" + (i + 1)+" :" );
                nom = Console.ReadLine();
                Console.WriteLine(" ");
                Console.Write("donner le lien du site: ");
                lien = Console.ReadLine();
                sites[nom] = lien;
                Console.WriteLine(" ");
            }// dict sites : (clé: nom du site / valeur: lien du site)
          





            //Telechargement du code html des sites entrés par l'utilisateur 
            Dictionary<string, string> result = await ( DownloadSites(sites)); // dict result : (clé:nom du site / valeur: contenu html téléchargé du site)
            Console.WriteLine(" ");
            Console.Write("vous voulez afficher le code html d'un site telechargé? (oui/non): ");
            string test = Console.ReadLine();
            Console.WriteLine(" ");



            //controle de saisie classique du reponse 'test'



            while (test!="oui" && test != "non")
            {
                Console.Write("vous voulez afficher le code html d'un site telechargé? (oui/non): ");
                test = Console.ReadLine();
                Console.WriteLine(" ");
            }




            //Affichage du code html desiré du liste(dict) des sites téléchargé



            string request; // site (code html) a affiché 
            while (test == "oui")
            {
                Console.Write("quelle site vous voulez savoir le code html: ");
                request = Console.ReadLine();
                while (!(result.ContainsKey(request)))
                {
                    Console.Write("voulez vous entrez un site qui existe dans la liste deja entree :");
                    Console.WriteLine(" ");
                    request = Console.ReadLine();
                }
                Console.WriteLine(" ");
                Console.WriteLine("pour le site " + request + "voici le code html : ");
                Console.WriteLine(result[request].Substring(0, Math.Min(100, result[request].Length)));

                Console.WriteLine(" ");
                Console.Write("vous voulez afficher le code html d'un autre site telechargé?: ");
                Console.WriteLine(" ");
                test = Console.ReadLine();
                while (test != "oui" && test != "non")
                {
                    Console.Write("vous voulez afficher le code html d'un autre site telechargé? (oui/non): ");
                    test = Console.ReadLine();
                    Console.WriteLine(" ");
                }


            }



        }





        
        static async Task<Dictionary<string, string>> DownloadSites(Dictionary<string, string> dict)
        { 
            HttpClient client = new HttpClient();

            Dictionary<string, string> output = new Dictionary<string, string>();
            Dictionary<string, Task<string>> tasks = new Dictionary<string, Task<string>>(); // valeur du type Task<string> pour pouvoir telecharger les sites en parallel
            foreach (var item in dict)
            { 
                try
                {
                    tasks[item.Key] = client.GetStringAsync(item.Value).WaitAsync(TimeSpan.FromSeconds(5)); // 'WaitAsync' pour eviter le blockage si un site n'est pas telechargé au bout du 5 sec
                }
                catch (InvalidOperationException)
                {
                    tasks[item.Key] = Task.FromResult("Code html non disponible");

                }
            }


            //cette boucle while est utilisé pour avoir des notifs en temps reel du quelle site a été telechargé avec succes et les sites non telechargé
            //et aussi pour remplisser le dict output qui est retourné a la fin 
            //les sites non telechargé (download > 5 sec ou lien invalid) leur valeur dans le dict c'est "code html non disponible)


            while (tasks.Count > 0)
            {
                Task<string> finishedTask = await Task.WhenAny(tasks.Values);
                string siteName=null;
                string html = null;

                //foreach pour savoir quelle taches est fini le premier afin de savoir le nom du site

                foreach (var task in tasks)
                {
                    if (finishedTask == task.Value)
                    {
                        siteName = task.Key;                        
                        break;
                    }

                }
                try
                {
                    html = await  finishedTask;
                    output[siteName] = html;
                    if (html != "Code html non disponible")
                    {
                        Console.WriteLine(siteName + " est telechargé avec succes ");
                    }
                    else
                    {
                        Console.WriteLine("le site " + siteName + " n'a pas pu etre telechargé");
                    }
                    
                }
                catch
                {
                    output[siteName] = "Code html non disponible";
                    Console.WriteLine("le site "+ siteName+ " n'a pas pu etre telechargé");
                    
                }
                tasks.Remove(siteName);



            }
            
            return output;
        }
        



    }
}
