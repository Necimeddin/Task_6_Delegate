using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static video_12_delegate.Program;

namespace video_12_delegate
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region delegate1
            //Console.WriteLine(Sum(IsEven, 5, 8, 12, 15, 14, 28));
            #endregion

            #region delegate2
            //metod
            //Writer writer = new Writer(WriterEven);
            //writer += WriterDivisibleBy3;

            ////anonim
            //writer += delegate (int n)
            //{
            //    Console.WriteLine($"Number {n} is {(n % 4 == 0 ? "divisible by 4" : "not divisible by 4")}");
            //};

            ////lambda
            //writer = n =>
            //{
            //    Console.WriteLine($"Number {n} is {(n % 5 == 0 ? "divisible by 5" : "not divisible by 5")}");
            //};

            //writer.Invoke(35);
            #endregion

            #region Action delegate
            //return type yox voidden istifade olunur

            //Action<string, int> action = delegate (string name, int age)
            //{
            //    Console.WriteLine($"Name is {name}, age is {age}");
            //};
            //action += WriterEven;
            //action += (c, d) =>
            //{
            //    Console.WriteLine($" New words {c}, New numbers {d}");

            //};
            #endregion

            #region Function delegate
            // return type ile
            //Func<Person, bool> check = CheckFromAzerbaijan;  //metod adi ile
            //check += delegate (Person P) { return P.Name.Length > 2; }; //anonim

            //check += p => p.Email.Contains("@");  //lamda

            //Person person = new Person()
            //{
            //    Name = "AAA",
            //    Email = "aa@asdgmail.com",
            //    Country = "Azerbaijan"
            //};

            //Console.WriteLine(check(person));
            #endregion

            #region tapsiriq delegate keyword
            //Choose choose = ChooseMethod;
            //Console.WriteLine("**Methods**  \n 1. Ayin adini yazdirmaq \n 2. Fesilin adini yazdirmaq");
            //Console.WriteLine("Bir method secin");
            //string method = Console.ReadLine();
            //Console.WriteLine("Bir ay secin");
            //byte month = byte.Parse(Console.ReadLine());
            //Console.WriteLine(choose.Invoke(method, month));
            #endregion

            #region tapsiriq action keyword
            //Console.WriteLine("**Methods**  \n 1. Ayin adini yazdirmaq \n 2. Fesilin adini yazdirmaq");
            //Action<string, byte> action;
            //Console.WriteLine("Bir method secin");
            //string method = Console.ReadLine();
            //Console.WriteLine("Bir ay secin");
            //byte month = byte.Parse(Console.ReadLine());

            //action = (method, month) => Console.ReadLine();
            //{
            //    if (method == "1")
            //    {
            //        PrintInfo("Daxil edilen reqeme uygun ay gosteren proqram");
            //        string Month;
            //        switch (month)
            //        {
            //            case 1:
            //                Month = "Yanvar";
            //                break;

            //            case 2:
            //                Month = "Fevral";
            //                break;

            //            case 3:
            //                Month = "Mart";
            //                break;

            //            case 4:
            //                Month = "Aprel";
            //                break;

            //            case 5:
            //                Month = "May";
            //                break;

            //            case 6:
            //                Month = "Iyun";
            //                break;

            //            case 7:
            //                Month = "Iyul";
            //                break;

            //            case 8:
            //                Month = "Avqust";
            //                break;

            //            case 9:
            //                Month = "Sentyabr";
            //                break;

            //            case 10:
            //                Month = "Oktyabr";
            //                break;

            //            case 11:
            //                Month = "Noyabr";
            //                break;

            //            case 12:
            //                Month = "Dekabr";
            //                break;
            //            default:
            //                Month = "Bele ay yoxdur";
            //                break;
            //        }
            //        Console.WriteLine(Month);
            //    }
            //    else if (method == "2")
            //    {
            //        PrintInfo("Daxil edilen reqeme uygun fesil gosteren proqram");
            //        string season;
            //        switch (month)
            //        {
            //            case 12:
            //            case 1:
            //            case 2:
            //                season = "Qis fesli";
            //                break;
            //            case 3:
            //            case 4:
            //            case 5:
            //                season = "YAz fesli";
            //                break;
            //            case 6:
            //            case 7:
            //            case 8:
            //                season = "Yay fesli";
            //                break;
            //            case 9:
            //            case 10:
            //            case 11:
            //                season = "Payiz fesli";
            //                break;
            //            default:
            //                season = "Bele ay yoxdur";
            //                break;
            //        }
            //        Console.WriteLine(season);
            //    }
            //}
            #endregion

            #region Sade tapsiriq
            //Writer writer = new Writer(WriterEven);
            //writer += delegate (int n)
            //{
            //    Console.WriteLine($"Number {n} is {(n % 5 == 0 ? "divisible by 5" : "not divisible by 5")}");
            //};
            //writer += delegate (int n)
            //{
            //    Console.WriteLine($"Number {n} is {(n > 0 ? "musbeet ededdir" : "menfi ededdir")}");
            //};
            //writer.Invoke(15);
            #endregion

            #region Video15 1ci tapsiriq
            //    List<string> words = new List<string>();
            //START:
            //    for (int i = 0; i < 3; i++)
            //    {
            //        Console.WriteLine("Bir soz daxil edin");
            //        string word = Console.ReadLine();
            //        words.Add(word);
            //    }
            //    Console.WriteLine("Yeniden sozleri daxil etmek isteyirsen? y/n");
            //    if (Console.ReadKey().Key == ConsoleKey.Y)
            //    {
            //        goto START;
            //    }
            //    Console.WriteLine("\n Icinde a herifi olan sozler");
            //    foreach (string i in ParseWorldList(words, i => i.Contains("a")))
            //    {
            //        Console.WriteLine(i);
            //    }
            //    Console.WriteLine("5 herfden cox olan sozler");
            //    foreach (string i in ParseWorldList(words, i => i.Length >= 5))
            //    {
            //        Console.WriteLine(i);
            //    }
            //    Console.WriteLine("Terkibinde u herfi olan sozleri silmek");
            //    foreach (string i in ParseWorldList(words, i => i.Contains("u")))
            //    {
            //        words.Remove(i);
            //        Console.WriteLine(i);
            //    }
            //    Console.WriteLine("Terkiibinde o herfi olan sozleri 'NOT ACCEPTED' ile evezlemek");
            //    foreach (string i in ParseWorldList(words, i => i.Contains("o")))
            //    {
            //        Console.WriteLine(i.Replace("o", "NOT ACCEPTED"));
            //    }
            #endregion

            #region Video15 2ci tapsiriq
            //ObservableCollection<string> words = new ObservableCollection<string>
            //{
            //    "Hello", "Car", "Home"
            //};
            //words.CollectionChanged += Word_CollectionChanged;
            //words.Add("Alma");
            //words[0] = "armud";
            //words.Remove("Car");
            #endregion

            #region Video15 3cu tapsiriq (event)
            //GameRecorder gameRecorder = new GameRecorder();
            //Game game1 = new Game
            //{
            //    Name = "aaa",
            //    Type = GameType.Action,
            //};
            //Game game2 = new Game
            //{
            //    Name = "bbb",
            //    Type = GameType.Shooter,
            //};
            //Game game3 = new Game
            //{
            //    Name = "ccc",
            //    Type = GameType.Quest
            //};
            //ConsoleServices console = new ConsoleServices();
            //gameRecorder.GameRecorded += console.OnGameRecorded;
            //gameRecorder.Record(game1);
            //gameRecorder.Record(game2);
            //gameRecorder.Record(game3);
            #endregion

            #region Video16
            //Temperature temperature = new Temperature();
            //temperature.TemperatureBelow20 += Check;
            //temperature.Temp = 17;
            #endregion
        }
        #region delegate1
        //public delegate bool Checkers(int x);
        //static bool IsEven(int a) => a % 2 == 0;
        //static bool IsDivisibleByThree(int a) => a % 3 == 0;
        //static bool IsDivisibleByFive(int a) => a % 5 == 0;
        //static int Sum(Checkers call, params int[] numbers)
        //{
        //    int sum = 0;
        //    foreach (var item in numbers)
        //    {
        //        if (call(item))
        //        {
        //            sum += item;
        //        }
        //    }
        //    return sum;
        //}
        #endregion

        #region delegate2
        //public delegate void Writer(int n);
        //static void WriterEven(int n)
        //{
        //    Console.WriteLine($"Number {n} is {(n % 2 == 0 ? "even" : "odd")}");
        //}
        //static void WriterDivisibleBy3(int n)
        //{
        //    Console.WriteLine($"Number {n} is {(n % 3 == 0 ? "divisible by 3" : "not divisible by 3")}");
        //}
        #endregion

        #region Action delegate
        //static void WriterEven(string a, int b)
        //{
        //    Console.WriteLine($"words {a}, numbers {b}");
        //}
        #endregion

        #region Function delegate
        //static bool CheckFromAzerbaijan(Person P) { return P.Country == "Azerbaijan"; }
        #endregion

        #region tapsiriq delegate keyword
        //public delegate string Print(byte Month);
        //public delegate string Choose(string method, byte month);

        //public static string TranslateMonthName(byte Month)
        //{
        //    string month;
        //    switch (Month)
        //    {
        //        case 1:
        //            month = "Yanvar";
        //            break;

        //        case 2:
        //            month = "Fevral";
        //            break;

        //        case 3:
        //            month = "Mart";
        //            break;

        //        case 4:
        //            month = "Aprel";
        //            break;

        //        case 5:
        //            month = "May";
        //            break;

        //        case 6:
        //            month = "Iyun";
        //            break;

        //        case 7:
        //            month = "Iyul";
        //            break;

        //        case 8:
        //            month = "Avqust";
        //            break;

        //        case 9:
        //            month = "Sentyabr";
        //            break;

        //        case 10:
        //            month = "Oktyabr";
        //            break;

        //        case 11:
        //            month = "Noyabr";
        //            break;

        //        case 12:
        //            month = "Dekabr";
        //            break;
        //        default:
        //            month = "Bele ay yoxdur";
        //            break;
        //    }
        //    return month;
        //}
        //public static string PrintSeasonName(byte Month)
        //{
        //    string season;
        //    switch (Month)
        //    {
        //        case 12:
        //        case 1:
        //        case 2:
        //            season = "Qis fesli";
        //            break;
        //        case 3:
        //        case 4:
        //        case 5:
        //            season = "YAz fesli";
        //            break;
        //        case 6:
        //        case 7:
        //        case 8:
        //            season = "Yay fesli";
        //            break;
        //        case 9:
        //        case 10:
        //        case 11:
        //            season = "Payiz fesli";
        //            break;
        //        default:
        //            season = "Bele ay yoxdur";
        //            break;
        //    }
        //    return season;
        //}
        //public static string ChooseMethod(string method, byte month)
        //{
        //    Print print = null;
        //    if (method == "1")
        //    {
        //        PrintInfo("Daxil edilen reqeme uygun ay gosteren proqram");
        //        print = TranslateMonthName;
        //    }
        //    else if (method == "2")
        //    {
        //        PrintInfo("Daxil edilen reqeme uygun fesil gosteren proqram");
        //        print = PrintSeasonName;
        //    }
        //    return print(month);
        //}
        //public static void PrintInfo(string Info)
        //{
        //    Console.WriteLine(Info);
        //}
        #endregion

        #region Sade tapsiriq
        //public delegate void Writer(int n);
        //static void WriterEven(int n)
        //{
        //    Console.WriteLine($"Number {n} is {(n%2 == 0 ? "even" : "odd")}");
        //}
        #endregion

        #region Video15 1ci tapsiriq

        //public delegate bool FilterString(string word);
        //public static List<string> ParseWorldList(List<string> words, FilterString filter)
        //{
        //    List<string> newWords = new List<string>();
        //    foreach (string item in words)
        //    {
        //        if (filter(item))
        //        {
        //            newWords.Add(item);
        //        }
        //    }
        //    return newWords;
        //}
        #endregion

        #region Video15 2ci tapsiriq
        //public static void Word_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        //{
        //    switch (e.Action)
        //    {
        //        case NotifyCollectionChangedAction.Add:
        //            Console.WriteLine($"Your words added {e.NewItems[0]}");
        //            break;
        //        case NotifyCollectionChangedAction.Remove:
        //            Console.WriteLine($"Your words added {e.OldItems[0]}");
        //            break;
        //        case NotifyCollectionChangedAction.Replace:
        //            Console.WriteLine($"Your words replace {e.OldItems[0]} => {e.NewItems[0]}");
        //            break;

        //    }
        //}
        #endregion

        #region Video15 3cu tapsiriq (event)
        //public enum GameType
        //{
        //    Shooter,
        //    Action,
        //    Quest
        //}
        #endregion

        #region Video16
        //public static void Check(int x)
        //{
        //    Console.WriteLine("20 dereceden asagidir");
        //}
        #endregion
    };
    #region Function delegate's class
    //public class Person
    //{
    //    public string Name { get; set; }
    //    public string Email { get; set; }
    //    public string Country { get; set; }

    //}
    #endregion

    #region Video15 3cu tapsiriq (event)
    //public class Game
    //{
    //    public string Name { get; set; }
    //    public GameType Type { get; set; }
    //}
    //public class GameRecorder
    //{
    //    public event EventHandler<GameEventArgs> GameRecorded;
    //    public void Record(Game game)
    //    {
    //        Console.WriteLine("Recording.....");
    //        OnGameRecorded(game);
    //    }
    //    public void OnGameRecorded(Game game)
    //    {
    //        GameRecorded?.Invoke(this, new GameEventArgs() { Game = game });
    //    }
    //}
    //public class GameEventArgs : EventArgs
    //{
    //    public Game Game { get; set; }
    //}
    //public class ConsoleServices
    //{
    //    public void OnGameRecorded(object sender, GameEventArgs args)
    //    {
    //        Console.WriteLine($"Print on console{args.Game.Name}");
    //    }
    //}
    #endregion

    #region Video16
    //public class Temperature
    //{
    //    public delegate void TemperatureHandler(int temperatur);
    //    public event TemperatureHandler TemperatureBelow20;
    //    private int _temp;
    //    public int Temp
    //    {
    //        get
    //        {
    //            return _temp;
    //        }
    //        set
    //        {
    //            if (value != 0)
    //            {
    //                _temp = value;
    //                if (Temp < 20)
    //                {
    //                    TemperatureBelow20?.Invoke(_temp);
    //                }
    //            }
    //        }
    //    }
    //}
    #endregion
}