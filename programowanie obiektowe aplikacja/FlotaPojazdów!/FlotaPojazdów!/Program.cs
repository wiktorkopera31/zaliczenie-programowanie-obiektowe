using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace FlotaPojazdów_
{
    class Program
    {
        static SqlRepository sqlRepo = new SqlRepository();
        static List<Pojazd> flota = new List<Pojazd>();

        static void Main(string[] args)
        {
            if (!EkranLogowania()) return;
            bool odswiezTabele = true;

            while (true)
            {
                try
                {
                    if (odswiezTabele)
                    {
                        WyswietlTabele("PANEL ZARZĄDZANIA FLOTĄ");
                        odswiezTabele = false;
                    }

                    Console.WriteLine("\n[F] FLOTA | [S] SERWIS | [Z] ZAPIS (TXT) | [X] WYJDŹ");
                    Console.Write("Wybór: ");
                    string w = Console.ReadLine()?.ToUpper();

                    if (string.IsNullOrEmpty(w)) { odswiezTabele = true; continue; }
                    if (w == "X") break;

                    if (w == "F") { MenuFlota(); odswiezTabele = true; }
                    else if (w == "S") { MenuSerwis(); odswiezTabele = true; }
                    else if (w == "Z") { MenuZapis(); odswiezTabele = true; }
                    else odswiezTabele = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd krytyczny aplikacji: " + ex.Message);
                    Console.ReadKey();
                    odswiezTabele = true;
                }
            }
        }

        static void WyczyscEkran()
        {
            try { Console.Clear(); Console.Write("\x1b[3J"); Console.Clear(); Console.SetCursorPosition(0, 0); } catch { }
        }

        static void WyswietlTabele(string tytul)
        {
            WyczyscEkran();
            flota = sqlRepo.PobierzWszystko();

            Console.WriteLine($"=== {tytul} ===");
            
            Console.WriteLine($"{"ID",-4} | {"TYP",-11} | {"MARKA",-10} | {"MODEL",-10} | {"VIN",-17} | {"STATUS",-10} | {"SZCZEGÓŁY"}");
            Console.WriteLine(new string('-', 110)); // Szersza linia

            if (flota.Count == 0)
            {
                Console.WriteLine("  --- BRAK POJAZDÓW W BAZIE ---");
            }
            else
            {
                foreach (var p in flota)
                {
                   
                    Console.WriteLine($"{p.Id,-4} | {p.Typ,-11} | {p.Marka,-10} | {p.Model,-10} | {p.VIN,-17} | {p.Status,-10} | {p.PobierzSzczegoly()}");
                }
            }
            Console.WriteLine(new string('-', 110));
        }

        static bool EkranLogowania()
        {
            WyczyscEkran();
            Console.WriteLine("LOGOWANIE: admin / admin123");
            Console.Write("Login: "); string l = Console.ReadLine();
            Console.Write("Hasło: "); string h = Console.ReadLine();
            return (l == "admin" && h == "admin123");
        }

        static void MenuFlota()
        {
            Console.WriteLine("\n[1] DODAJ | [2] EDYTUJ | [3] USUŃ | [=] POWRÓT");
            Console.Write("Wybór: ");
            string w = Console.ReadLine();
            if (w == "1") MenuDodajPojazd();
            else if (w == "2") MenuEdytujPojazd();
            else if (w == "3") MenuUsunPojazd();
        }

        static void MenuSerwis()
        {
            Console.WriteLine("\n=== MENU SERWISOWE ===");
            Console.WriteLine("[1] NOWY WPIS | [2] EDYTUJ WPIS | [3] KARTA AUTA | [4] KARTA WSZYSTKICH | [=] POWRÓT");
            Console.Write("Wybór: ");
            string w = Console.ReadLine();
            if (w == "1") MenuDodajSerwis();
            else if (w == "2") MenuEdytujSerwis();
            else if (w == "3") MenuKartaPojazdu();
            else if (w == "4") MenuWszystkieSerwisy();
        }

        static void MenuDodajPojazd()
        {
            WyczyscEkran();
            Console.WriteLine("=== DODAWANIE POJAZDU ===");
            Console.WriteLine("TYP: 1.Osobowy 2.Ciezarowy 3.Motocykl 4.Bus 5.Przyczepa 6.Naczepa [=] Anuluj");
            Console.Write("Wybierz typ: ");

            string tInput = "";

            
            while (true)
            {
                
                var k = Console.ReadKey(true);

                // Jeśli to '=' wychodzimy
                if (k.KeyChar == '=') return;

                // Jeśli to cyfra od 1 do 6
                if (k.KeyChar >= '1' && k.KeyChar <= '6')
                {
                    Console.Write(k.KeyChar); 
                    Console.WriteLine();      
                    tInput = k.KeyChar.ToString();
                    break; 
                }
                
            }
            

            string t = tInput switch
            {
                "1" => "Osobowy",
                "2" => "Ciezarowy",
                "3" => "Motocykl",
                "4" => "Bus",
                "5" => "Przyczepa",
                "6" => "Naczepa",
                _ => "Inny"
            };

            Console.Write("Marka: "); string ma = Console.ReadLine();
            if (ma == "=") return;

            Console.Write("Model: "); string mo = Console.ReadLine();
            if (mo == "=") return;

            int r = PobierzLiczbe("Rok produkcji");
            if (r == -99) return;

            Console.Write("VIN: "); string v = Console.ReadLine();
            if (v == "=") return;

            try
            {
                sqlRepo.Dodaj(t, ma, mo, r, v, 5, 0, "Wolny");
                WyswietlSukces("Pojazd dodany!");
            }
            catch (Exception ex)
            {
                WyswietlBlad(ex.Message);
                Console.ReadKey();
            }
        }


        static void MenuEdytujPojazd()
        {
            WyswietlTabele("EDYCJA POJAZDU");

            int id = PobierzLiczbe("Podaj ID pojazdu");
            if (id == -99) return;

            Pojazd p = flota.FirstOrDefault(x => x.Id == id);
            if (p == null)
            {
                WyswietlBlad("Brak ID!");
                return;
            }

            Console.WriteLine($"\nEdytujesz: {p.Typ} {p.Marka} {p.Model} (ID: {p.Id})");
            Console.WriteLine("Wybierz co chcesz zmienić:");
            Console.WriteLine("1. Marka");
            Console.WriteLine("2. Model");
            Console.WriteLine("3. Status");

            bool maMiejsca = p is PojazdSilnikowy; 
            bool maLadow = p is Ciezarowy || p is PojazdBezsilnikowy; 

            if (maMiejsca) Console.WriteLine("4. Ilość Miejsc");
            if (maLadow) Console.WriteLine("5. Ładowność (kg)");

            Console.WriteLine("[=] Anuluj");
            Console.Write("Wybór: ");
            // -------------------------------

            string w = Console.ReadLine();
            if (w == "=") return;

            try
            {
                switch (w)
                {
                    case "1":
                        Console.Write("Nowa Marka: ");
                        string nm = Console.ReadLine();
                        if (nm != "=") sqlRepo.Edytuj(id, "Marka", nm);
                        break;

                    case "2":
                        Console.Write("Nowy Model: ");
                        string nmo = Console.ReadLine();
                        if (nmo != "=") sqlRepo.Edytuj(id, "Model", nmo);
                        break;

                    case "3":
                        sqlRepo.Edytuj(id, "Status", WybierzStatus());
                        break;

                    case "4":
                        if (maMiejsca)
                        {
                            int m = PobierzLiczbe("Nowa ilość miejsc");
                            if (m != -99) sqlRepo.Edytuj(id, "IloscMiejsc", m);
                        }
                        else WyswietlBlad("Ten pojazd nie ma parametru 'Ilość Miejsc'!");
                        break;

                    case "5":
                        if (maLadow)
                        {
                            int l = PobierzLiczbe("Nowa ładowność (kg)");
                            if (l != -99) sqlRepo.Edytuj(id, "Ladownosc_kg", l);
                        }
                        else WyswietlBlad("Ten pojazd nie ma parametru 'Ładowność'!");
                        break;

                    default:
                        WyswietlBlad("Nieprawidłowa opcja.");
                        return;
                }

                WyswietlSukces("Zaktualizowano dane pojazdu.");
            }
            catch (Exception ex)
            {
                WyswietlBlad("Błąd bazy danych: " + ex.Message);
            }
        }

        static void MenuUsunPojazd()
        {
            int id = PobierzLiczbe("ID do usunięcia");
            if (id != -99) { sqlRepo.UsunZBazy(id); WyswietlSukces("Usunięto."); }
        }

        static void MenuDodajSerwis()
        {
            int id = PobierzLiczbe("ID pojazdu");
            if (id == -99) return;
            if (!flota.Any(p => p.Id == id)) { WyswietlBlad("Brak takiego ID!"); return; }

            Console.Write("Opis: "); string o = Console.ReadLine();
            Console.Write("Koszt: "); decimal.TryParse(Console.ReadLine(), out decimal k);
            int p = PobierzLiczbe("Przebieg");

            sqlRepo.DodajSerwis(id, o, k, p, DateTime.Now);
            sqlRepo.Edytuj(id, "Status", "Serwis");
            WyswietlSukces("Dodano serwis.");
        }

        static void MenuEdytujSerwis()
        {
            
            WyswietlTabele("EDYCJA SERWISU - WYBIERZ POJAZD");

            int id = PobierzLiczbe("Podaj ID pojazdu");
            if (id == -99) return;

            
            if (!flota.Any(p => p.Id == id))
            {
                WyswietlBlad($"BŁĄD: Nie znaleziono pojazdu o ID {id}!");
                return;
            }

            
            WyczyscEkran();
            Console.WriteLine($"=== HISTORIA NAPRAW POJAZDU ID {id} ===");

            var hist = sqlRepo.PobierzHistoriePojazdu(id);

            if (hist.Count == 0)
            {
                Console.WriteLine("Ten pojazd nie ma jeszcze historii serwisowej.");
                Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić...");
                Console.ReadKey();
                return;
            }

            
            foreach (var h in hist) Console.WriteLine(h);

            int sId = PobierzLiczbe("\nPodaj ID WPISU (SerwisId) do edycji");
            if (sId == -99) return;

            Console.Write("Nowy opis: ");
            string o = Console.ReadLine();
            if (o == "=") return;

            Console.Write("Nowy koszt: ");
            string kStr = Console.ReadLine();
            if (kStr == "=") return;
            decimal.TryParse(kStr, out decimal k);

            int p = PobierzLiczbe("Nowy przebieg");
            if (p == -99) return;

            try
            {
                sqlRepo.EdytujSerwis(sId, o, k, p, DateTime.Now);
                WyswietlSukces("Zaktualizowano wpis serwisowy.");
            }
            catch (Exception ex)
            {
                WyswietlBlad("Błąd zapisu: " + ex.Message);
            }
        }

        static void MenuKartaPojazdu()
        {
            int id = PobierzLiczbe("ID pojazdu");
            if (id != -99)
            {
                var h = sqlRepo.PobierzHistoriePojazdu(id);
                if (h.Count == 0) Console.WriteLine("Brak historii.");
                else foreach (var x in h) Console.WriteLine(x);
                Console.ReadKey();
            }
        }

        static void MenuWszystkieSerwisy()
        {
            var g = sqlRepo.PobierzWszystkieSerwisyGrupowane();
            foreach (var x in g)
            {
                Console.WriteLine("\nPOJAZD: " + x.Key);
                foreach (var s in x.Value) Console.WriteLine(s);
            }
            Console.ReadKey();
        }

        static void MenuZapis()
        {
            Console.WriteLine("1.Flota 2.Serwis");
            string w = Console.ReadLine();
            if (w == "1")
            {
                using (StreamWriter sw = new StreamWriter("Raport_Flota.txt", false, Encoding.UTF8))
                    foreach (var p in flota) sw.WriteLine($"{p.Id} | {p.Marka} {p.Model} | {p.VIN}");
            }
            else if (w == "2")
            {
                var g = sqlRepo.PobierzWszystkieSerwisyGrupowane();
                using (StreamWriter sw = new StreamWriter("Raport_Serwis.txt", false, Encoding.UTF8))
                    foreach (var x in g) { sw.WriteLine("\n" + x.Key); foreach (var s in x.Value) sw.WriteLine(s); }
            }
            WyswietlSukces("Zapisano do pliku TXT.");
        }

        static string WybierzStatus() { Console.WriteLine("1.Wolny 2.W trasie 3.Serwis"); return Console.ReadLine() switch { "2" => "Na wyjezdzie", "3" => "Serwis", _ => "Wolny" }; }
        static int PobierzLiczbe(string m) { Console.Write($"{m}: "); if (int.TryParse(Console.ReadLine(), out int i)) return i; return -99; }
        static void WyswietlSukces(string m) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(m); Console.ResetColor(); Thread.Sleep(1000); }
        static void WyswietlBlad(string m) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine(m); Console.ResetColor(); Thread.Sleep(1000); }
    }
}