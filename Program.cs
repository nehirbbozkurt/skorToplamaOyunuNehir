using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace BenimSkorOyunum
{
    class Program
    {
        const int Genislik = 35;
        const int Yukseklik = 18;
        const char Karakterim = '@'; 
        const char PuanSimgesi = '*'; 
        const char EngelSimgesi = 'X'; 
        const string LogYolu = "debug_log.txt";
        const string SkorDosyasi = "highscore.txt";

        static string oyuncuAdi = "";
        static int karakterX = Genislik / 2;
        static int skorTablosu = 0;
        static int enYuksekSkor = 0;
        static bool oyunAktif = true;
        static List<EkrandaUcusanNesne> nesneListesi = new List<EkrandaUcusanNesne>();
        static Random rgn = new Random();
        static int gecikmeSuresi = 150; 
        static DateTime baslangicZamani;

        struct EkrandaUcusanNesne 
        { 
            public int x; 
            public int y; 
            public bool tehlikeliMi; 
        }

        static void Main()
        {
            Console.Title = "Skor Toplama Oyunu v1.2";
            
            GirisEkrani();
            
            Console.Clear();
            Console.CursorVisible = false;
            File.WriteAllText(LogYolu, $"--- OTURUM ACILDI: {DateTime.Now} | Oyuncu: {oyuncuAdi} ---\n");

            baslangicZamani = DateTime.Now;

            while (oyunAktif)
            {
                if ((DateTime.Now - baslangicZamani).TotalSeconds >= 60)
                {
                    oyunAktif = false;
                }

                if (oyunAktif)
                {
                    GirisleriAl();
                    DunayiGuncelle();
                    EkranaBas();
                    Thread.Sleep(gecikmeSuresi); 
                }
            }

            OyunBittiEkrani();
        }

        static void GirisEkrani()
        {
            if (File.Exists(SkorDosyasi))
            {
                int.TryParse(File.ReadAllText(SkorDosyasi), out enYuksekSkor);
            }

            Console.WriteLine("*************");
            Console.WriteLine("   SKOR TOPLAMA OYUNUNA HOS GELDIN  ");
            Console.WriteLine($"   REKOR: {enYuksekSkor} PUAN");
            Console.WriteLine("*************");
            Console.Write("\nLutfen adini yaz: ");
            oyuncuAdi = Console.ReadLine();
            
            if (string.IsNullOrEmpty(oyuncuAdi)) oyuncuAdi = "Misafir";
        }

        static void GirisleriAl()
        {
            if (Console.KeyAvailable)
            {
                var basilanTus = Console.ReadKey(true).Key;
                if (basilanTus == ConsoleKey.LeftArrow && karakterX > 0) karakterX--;
                if (basilanTus == ConsoleKey.RightArrow && karakterX < Genislik - 1) karakterX++;

                LogYazdir($"INPUT -> key={basilanTus} playerX={karakterX} playerY={Yukseklik-1}");
            }
        }

        static void DunayiGuncelle()
        {
            if (rgn.Next(0, 100) < 20)
            {
                bool engelMi = rgn.Next(0, 100) < 25; 
                nesneListesi.Add(new EkrandaUcusanNesne { x = rgn.Next(0, Genislik), y = 0, tehlikeliMi = engelMi });
                LogYazdir($"UPDATE -> itemSpawned x={nesneListesi[nesneListesi.Count-1].x} isHazard={engelMi}");
            }

            for (int i = nesneListesi.Count - 1; i >= 0; i--)
            {
                var n = nesneListesi[i];
                n.y++;
                nesneListesi[i] = n;
                
                LogYazdir($"OBJECT_MOVE -> id={i} newY={n.y}");

                if (n.y == Yukseklik - 1 && n.x == karakterX)
                {
                    if (n.tehlikeliMi)
                    {
                        LogYazdir("COLLISION -> Engel carpti!");
                        oyunAktif = false;
                    }
                    else
                    {
                        skorTablosu += 10;
                        LogYazdir($"COLLISION -> Yildiz toplandi! score={skorTablosu}");
                        
                        if (gecikmeSuresi > 30) {
                            gecikmeSuresi -= 4; 
                            LogYazdir($"SPEED_UP -> delay={gecikmeSuresi}");
                        }
                    }
                    nesneListesi.RemoveAt(i);
                }
                else if (n.y >= Yukseklik)
                {
                    nesneListesi.RemoveAt(i);
                }
            }
        }

        static void EkranaBas()
        {
            Console.SetCursorPosition(0, 0);
            int kalanSure = 60 - (int)(DateTime.Now - baslangicZamani).TotalSeconds;
            if (kalanSure < 0) kalanSure = 0;
            Console.WriteLine($"OYUNCU: {oyuncuAdi} | SKOR: {skorTablosu} | REKOR: {enYuksekSkor} | SURE: {kalanSure}  ");

            char[,] sahne = new char[Yukseklik, Genislik];
            for (int y = 0; y < Yukseklik; y++)
                for (int x = 0; x < Genislik; x++) sahne[y, x] = ' ';

            foreach (var n in nesneListesi)
                if (n.y < Yukseklik) sahne[n.y, n.x] = n.tehlikeliMi ? EngelSimgesi : PuanSimgesi;

            sahne[Yukseklik - 1, karakterX] = Karakterim;

            for (int y = 0; y < Yukseklik; y++)
            {
                for (int x = 0; x < Genislik; x++) Console.Write(sahne[y, x]);
                Console.WriteLine();
            }
        }

        static void LogYazdir(string metin)
        {
            try {
                File.AppendAllText(LogYolu, metin + Environment.NewLine);
            } catch { }
        }

        static void OyunBittiEkrani()
        {
            Console.Clear();
            bool yeniRekor = false;

            if (skorTablosu > enYuksekSkor)
            {
                enYuksekSkor = skorTablosu;
                File.WriteAllText(SkorDosyasi, enYuksekSkor.ToString());
                yeniRekor = true;
            }

            Console.WriteLine("-----------------------------------");
            Console.WriteLine("          OYUN SONA ERDI           ");
            Console.WriteLine($"      Oyuncu: {oyuncuAdi}");
            Console.WriteLine($"      Skorun: {skorTablosu}");
            
            if(yeniRekor) Console.WriteLine("   * TEBRIKLER: YENI REKOR! *");
            else Console.WriteLine($"      En Yuksek Skor: {enYuksekSkor}");

            Console.WriteLine("-----------------------------------");
            LogYazdir($"GAME_OVER -> finalScore={skorTablosu}");
            Console.WriteLine("\nCikmak icin bir tusa bas...");
            Console.ReadKey();
        }
    }
}