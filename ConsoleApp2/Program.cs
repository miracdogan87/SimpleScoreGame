using System;

class Program
{
    static string logDosyasi = "oyun_log.txt";
    static void Main(string[] args)
    {      
        //konsol ozellikleri
        int width = 30;
        int height = 20;      
        Console.SetWindowSize(width, height + 2);
        Console.SetBufferSize(width, height + 2);
        Console.CursorVisible = false;
        //karakter ozellikleri
        char skorkarakteri = '*';
        int skorX = new Random().Next(0,width);
        int skorY = 0;

        char karakter = '#';
        int karX = width / 2;
        int karY = height - 2;

        EkranaYaz(karX, karY, karakter);

        //oyun kurallari
        int skor = 0;
        int hedefskor = 5;
        bool devam = true;
        int sayac = 0;
        long baslangicZamani = Environment.TickCount;
        int maxSure = 20;

        while (devam == true)
        {
            long gecensure = (Environment.TickCount - baslangicZamani) / 1000;
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tus = Console.ReadKey(true);
                EkranaYaz(karX, karY, ' ');

                if (tus.Key == ConsoleKey.LeftArrow && karX > 0)
                {
                    karX = karX - 1;
                    LogAl($"INPUT → key = LeftArrow playerX ={karX} playerY ={karY} ");
                }
                else if (tus.Key == ConsoleKey.LeftArrow && karX == 0)
                {
                    LogAl($"INPUT → key = LeftArrow playerX ={karX} playerY ={karY} ");
                }
                if (tus.Key == ConsoleKey.RightArrow && karX < width-1)
                {
                    karX = karX + 1;
                    LogAl($"INPUT → key = RightArrow playerX ={karX} playerY ={karY} ");
                }
                else if (tus.Key == ConsoleKey.RightArrow && karX == width)
                {
                    LogAl($"INPUT → key = RightArrow playerX ={karX} playerY ={karY} ");
                }
            }
            
            

                if (skorY > height - 2)
                {
                    EkranaYaz(skorX, skorY, ' ');
                    skorY = 0;
                skorX = new Random().Next(0, width);
                LogAl($"UPDATE->itemSpawned x={skorX} y={skorY}");
                }
                EkranaYaz(skorX, skorY, skorkarakteri);

            if (karX == skorX && skorY == karY)
            {
                skor = skor + 1;
                EkranaYaz(skorX, skorY, ' ');
                skorY = 0;
                skorX = new Random().Next(0, width);
                LogAl($"Collision->score={skor} ");

            }
            else
            {
                LogAl($"No collision detected");
            }

            if (skor >= hedefskor)
            {
                devam = false;
                LogAl($"Target reached->game finished");
            }
            EkranaYaz(skorX, skorY, ' ');
            LogAl($"UPDATE->itemMoved from: x={skorX} y={skorY} to: x={skorX} y={skorY+1}");
            skorY++;
            EkranaYaz(karX, karY, karakter);
            EkranaYaz(skorX, skorY, skorkarakteri);
            if (gecensure >= maxSure)
            {
                LogAl($"Game over->time is up");
                devam = false;
                Console.WriteLine("\nOyun bitti");
                break;
            }
            Console.SetCursorPosition(0, height);
            Console.Write("Skor:" + skor + "/" + hedefskor + "|" + "Sure:" + (maxSure - gecensure)+"       ");
            Thread.Sleep(100);

        
            }

        




        }


    
    static void EkranaYaz(int x, int y,char c)
    {
        Console.SetCursorPosition(x, y);
        Console.Write(c);
    }
    static void LogAl(string mesaj)
    {
        try
        {
            File.AppendAllText(logDosyasi, mesaj + Environment.NewLine);
        }
        catch (Exception){}
    }


}
