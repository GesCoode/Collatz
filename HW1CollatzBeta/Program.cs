using System;

class Program
{
    static void Main()
    {
        for (int i = 0; i < 4; i++)
        {
            while (true)
            {
                string RawInput1 = Console.ReadLine();
                if (int.TryParse(RawInput1, out int Inp1) && Inp1 < 1000000 && Inp1 > 0)
                {
                    CollatzCheck(Inp1);
                    break;
                }
            }
        }
    }

    static void CollatzCheck(int Number)
    {
        int Steps = 0;
        long TempNum = Number;

        while (TempNum > 1)
        {
            if (TempNum % 2 == 0)
            {
                TempNum = TempNum / 2;
            }
            else
            {
                TempNum = TempNum * 3 + 1;
            }

            Steps++;
        }

        Console.WriteLine($"{Steps}");
    }
}