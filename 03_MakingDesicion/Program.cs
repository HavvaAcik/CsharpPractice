using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_MakingDesicion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region IF

            //Console.Write(" Liütfen şifreyi giriniz.");
            //string password;
            //password = Console.ReadLine();
            //if(password == "abcd")
            //{
            //    Console.WriteLine("şifre doğru");
            //}
            //else
            //{
            //    Console.WriteLine("şifre yanlış");
            //}

            //string capital, country;
            //Console.Write("Başkenti giriniz:");
            //capital = Console.ReadLine();

            //Console.Write("Ülkeyi giriniz:");
            //country = Console.ReadLine();

            //if(capital == "Ankara" & country == "Türkiye")
            //{
            //    Console.Write("Veriler doğrulandı");
            //}
            //else
            //{
            //    Console.Write("Hatalı bilgi");
            //}

            //int number;
            //Console.Write("sayıyı giriniz:");
            //number = int.Parse(Console.ReadLine());
            //if(number == 5)
            //{
            //    Console.WriteLine("sayı doğru");
            //}
            //else
            //{
            //    Console.WriteLine("sayı hatalı");
            //}

            int exam1, exam2, exam3, average;
            string result;
            result = "hata";
            Console.Write("Sınav 1 : ");
            exam1 = int.Parse(Console.ReadLine());
            Console.Write("Sınav 2 : ");
            exam2 = int.Parse(Console.ReadLine());
            Console.Write("Sınav 3 : ");
            exam3 = int.Parse(Console.ReadLine());

            average = (exam1 + exam2 + exam3) / 3;
            Console.WriteLine(average);

            if(average>0 & average <= 50)
            {
                result = "Sonuç çok kötü";
            }
            if(average >50 & average <= 70)
            {
                result = "sonuç ortalama ";
            }
            if(average >70 & average <= 80)
            {
                result = " sonuç iyi";
            }
            if (average > 80)
            {
                result = " Sonuç harika. Tebrikss";
            }
            
                Console.WriteLine(result);

            #endregion



            Console.Read();
        }
    }
}
