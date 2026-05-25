using System;
using System.Numerics;  

namespace Laboratornaya_rabota_2_Shakirova_BPI_24_01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Нахождения цифрового корня числа");

            BigInteger number = Prvk("введи целое число: ");
            BigInteger result = DigitalRoot(number);

            Console.WriteLine($"\nцифровой корень числа {number} = {result}");
        }

        static BigInteger DigitalRoot(BigInteger n)
        {
            n = BigInteger.Abs(n);

            if (n < 10)
                return n;

            BigInteger sum = 0;
            BigInteger temp = n;

            while (temp > 0)
            {
                sum += temp % 10;
                temp /= 10;
            }

            return DigitalRoot(sum);
        }

        static BigInteger Prvk(string text)  
        {
            BigInteger x;
            while (true)
            {
                Console.Write(text);
                if (BigInteger.TryParse(Console.ReadLine(), out x))
                    return x;
                Console.WriteLine("зай, не правильно, введи целое число");
            }
        }
    }
}