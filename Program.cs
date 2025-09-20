using System;
using System.Diagnostics;
using System.IO;

namespace ProgettoScuola
{
    public class FileManager  //DICHIARAZIONE DI UNA CLASSE FileManager per gestire le operazioni sui file
    {
        public void SalvaVotiSuFile(List<Studente> studenti, string filePath) //metodo per salvare i voti su file.prende in input una lista
        {                                                                     //di tipo Studente e il percorso del file dove andremo a salvare i voti

            using (StreamWriter writer = new StreamWriter(filePath, true)) //crea un oggetto StreamWriter per scrivere su un file specificato da filePath 
                                                                           //il secondo parametro booleano, true ,indica che vogliamo aggiungere i dati alla fine del file esistente,
            {                                                              // e che se il file non esiste lo crea. https://learn.microsoft.com/it-it/dotnet/api/system.io.streamwriter.-ctor?view=net-8.0
                foreach (var studente in studenti)                          
                {
                        writer.WriteLine($"{studente.nome},{studente.voto}");
                }
                Console.WriteLine("I voti sono stati salvati suL file.");
                Console.WriteLine("--------------------.");
            }
        }

        public void cancellaTuttoNelFile(string filePath)
        {
            if (!File.Exists(filePath))                                    //Se il file non esiste, stampa un messaggio e ritorna dal metodo    
            {                                                                  
                Console.WriteLine("Il file non esiste.");
                return;
            }
           
            File.WriteAllText(filePath, string.Empty);                         
            Console.WriteLine("I campi sono stati cancellati.");
        }

        public void SalvaPresenzeSuFile(List<Studente> studenti, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                foreach (var studente in studenti)
                {
                    writer.WriteLine($"{studente.nome},{studente.presenza:dd/MM/yyyy HH:mm:ss}");
                }
                Console.WriteLine("--------------------.");
            }
        }

    }
    public class Menu
    {
        string filePath = "C:\\Users\\Alex\\Desktop\\corso talent-form\\ProgettoScuola\\studenti.csv"; //percorso del file dove andremo a salvare i voti e le presenze
                                                                                                       //cambiarlo in base al proprio pc se si vuole testare il programma
        List<Studente> studenti = new List<Studente> { }; //dichiarazione di una lista di tipo Studente

        FileManager fManager = new FileManager();   //dichiarazione di un oggetto di tipo FileManager per poter utilizzare i metodi della classe FileManager
        public Menu(List<Studente> s) //Costruttore della classe Menu che prende in input una lista di tipo Studente
        {
            studenti = s;
        }
        public void VisualizzaMenu()
        {
            Console.WriteLine("1. Visualizza voti");
            Console.WriteLine("2. Visualizza presenze");
            Console.WriteLine("3. Salva voti su file");
            Console.WriteLine("4. Salva presenze su file");
            Console.WriteLine("5. Cancella tutti i campi del file");
            Console.WriteLine("6. Esci \n");
            Console.Write("Seleziona un'opzione:");
            
            string scelta = Console.ReadLine();
            Console.WriteLine("\n----------\n");

            switch (scelta) //switch per gestire le varie opzioni del menu
            {
                case "1":
                    foreach (var studente in studenti) { studente.NomeVoto(); }
                    break;
                case "2":
                    foreach (var studente in studenti) { studente.NomePresenza(); }
                    break;
                case "3":
                    fManager.SalvaVotiSuFile(studenti, filePath);
                    break;
                case "4":
                    fManager.SalvaPresenzeSuFile(studenti, filePath);
                    break;
                case "5": 
                    Console.WriteLine("6. Sei sicuro di voler cancellare i campi del file?");
                    string risposta = Console.ReadLine();
                    if (risposta.Trim().ToLower() == "si") fManager.cancellaTuttoNelFile(filePath);
                    break;
                case "6":
                    Environment.Exit(0); // Metodo della classe Environment di .NET che termina il processo corrente e restituisce un codice di uscita al sistema operativo.
                    break;                  //Usare 0 (zero) per indicare che il processo è stato completato correttamente. https://learn.microsoft.com/it-it/dotnet/api/system.environment.exit?view=net-8.0
                default: 
                    Console.WriteLine("Scelta non valida"); break;
            }//fine switch - attenzione alle parentesi graffe, esse vanno sempre a chiudere il blocco di codice aperto, in questo caso lo switch, ma anche nelle funzioni ,nelle classi, nei cicli for, foreach, while, do-while e negli if-else.
            Console.WriteLine("\n----------\n");
        }
    }
    public class Studente //DICHIARAZIONE DI UNA CLASSE Studente
    {
        // dichiarazione delle proprietà della classe
        public string nome { get; }
        public int voto { get; }
        public DateTime presenza { get; }

        // Costruttore della classe
        public Studente(string name, int grade, DateTime orario)
        {
            nome = name;
            voto = grade;
            presenza = orario;
        }

        // Metodi della classe
        public void NomeVoto()
        {
            Console.WriteLine($"-{nome} : {voto} ");
        }

        public void NomePresenza()
        {
            Console.WriteLine($"-{nome} : {presenza:dd/MM/yyyy HH:mm:ss} ");
        }
    }

    internal class Program
    {
        static void animation()
        {
            List<char> anim = new List<char> { '/', '-', '\\', '|', '/', '-', '\\', '|', '/', '-', '\\', '|' };

            Thread.Sleep(1);
            foreach (var item in anim)
            {
                Console.Write($"\r{item} Benvenuto al Menu della Scuola! {item} ");
                Thread.Sleep(100);
            }
            Console.Write("\n");


            string spazi = new string(' ', 10); 
            List<char> scrittaTalent = new List<char> { 'T', 'a', 'l', 'e', 'n', 't', '-', 'F', 'o', 'r', 'm' };


            foreach (var lettera in scrittaTalent)
            {
                Console.Write($"\r{spazi}"); 
                Console.Write($"\r{spazi}{new string('-', scrittaTalent.IndexOf(lettera))}{lettera}");
                Thread.Sleep(100);
                
            }
            Console.Write($"\r{spazi}Talent-Form       \n");
            Console.WriteLine($"{spazi} ----------");
        } //animazione per il menu - irrilevante ai fini del progetto
        static void Main(string[] args)
        {
            Studente s1 = new Studente("Alice", 8, new DateTime(2023, 9, 1, 10, 30, 0)); //creazione di 10 oggetti di tipo Studente con nome, voto e orario di presenza
            Studente s2 = new Studente("Bob", 7, new DateTime(2023, 9, 1, 11, 30, 0));
            Studente s3 = new Studente("Carla", 9, new DateTime(2023, 9, 1, 12, 30, 0));
            Studente s4 = new Studente("Daniele", 6, new DateTime(2023, 9, 1, 13, 30, 0));
            Studente s5 = new Studente("Elena", 10, new DateTime(2023, 9, 1, 14, 30, 0));
            Studente s6 = new Studente("Fabio", 5, new DateTime(2023, 9, 1, 15, 30, 0));
            Studente s7 = new Studente("Giulia", 8, new DateTime(2023, 9, 1, 16, 30, 0));
            Studente s8 = new Studente("Luca", 7, new DateTime(2023, 9, 1, 17, 30, 0));
            Studente s9 = new Studente("Marta", 9, new DateTime(2023, 9, 1, 18, 30, 0));
            Studente s10 = new Studente("Nico", 6, new DateTime(2023, 9, 1, 19, 30, 0));

            List<Studente> studenti = new List<Studente> { s1, s2, s3, s4, s5, s6, s7, s8, s9, s10 }; //creazione di una lista di tipo Studente e inserimento degli oggetti creati precedentemente


            Menu menu = new Menu(studenti); //creazione di un oggetto di tipo Menu e passaggio della lista di studenti al costruttore della classe Menu

            animation();
            
            while (true) //ciclo infinito per visualizzare il menu finché l'utente non decide di uscire
            {
               menu.VisualizzaMenu(); //chiamata al metodo VisualizzaMenu dell'oggetto menu per visualizzare il menu e gestire le scelte dell'utente                                      
            }                         //notasi come si apellano i metodi delle classi tramite l'oggetto creato dalla classe stessa 
                                      //Menu menu = new Menu(studenti); -> menu.VisualizzaMenu();
        }                             // allo stesso modo in cui ad esempio Environment.Exit(0); viene chiamato il metodo Exit della classe Environment
    }
}//FINE PROGRAMMA




