// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
switch (x)
{
    case 1:
        Console.WriteLine("Bir");
        break;
    case 2:
        Console.WriteLine("İki");
        break;
    default:
        Console.WriteLine("Naməlum");
        break;
}

using System;

class Program
{
    static void Main()
    {
        int cem = 0, say = 0;

        for (int i = 1; i <= 30; i++)
        {
            if (i % 5 == 0) // 5-ə bölünürsə
            {
                cem += i;
                say++;
            }
        }

        if (say > 0)
        {
            double orta = (double)cem / say;
            Console.WriteLine("1-dən 30-a qədər 5-ə bölünən ədədlərin ədədi ortası: " + orta);
        }
        else
        {
            Console.WriteLine("Heç bir ədəd 5-ə bölünmür!");
        }
    



