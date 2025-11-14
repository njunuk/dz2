using System;

namespace dz2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int sum = 0;
            //int n = 0;
            //char lo = '+';

            //Console.Write("Enter equation: ");
            //string eq = Console.ReadLine();
            //for (int i = 0; i < eq.Length; i++)
            //{
            //    if (char.IsDigit(eq[i]))
            //    {
            //        n = n * 10 + (eq[i] - '0');
            //    }
            //    else if (eq[i] == '+')
            //    {
            //        if (lo == '+') sum += n;
            //        else sum -= n;

            //        lo = '+';
            //        n = 0;
            //    }
            //    else if (eq[i] == '-')
            //    {
            //        if (lo == '+') sum += n;
            //        else sum -= n;

            //        lo = '-';
            //        n = 0;
            //    }
            //}

            //if (lo == '+') sum += n;
            //else sum -= n;

            //Console.WriteLine("Результат: " + sum);

            //zav2
            //Console.Write("Enter content: ");
            //string content = Console.ReadLine();
            //Console.Write("Enter how much to shift: ");
            //int shift = int.Parse(Console.ReadLine());
            //string result = "";

            //foreach (char c in content)
            //{
            //    if (char.IsLetter(c))
            //    {
            //        char baseChar = char.IsUpper(c) ? 'A' : 'a';
            //        result += (char)((c - baseChar + shift) % 26 + baseChar);
            //    }
            //    else {
            //        result += c;
            //    }
            //}
            //Console.Write(result);

            //zav3
            Console.Write("Enter text: ");
            string text = Console.ReadLine();
            Console.Write("Enter word: ");
            string word = Console.ReadLine();
            string replacment = "";

            int count = text.Split(new string[] { word }, StringSplitOptions.None).Length - 1;
            for (int i = 0; i < word.Length; i++)
            {
                replacment += '*';
            }
            string censored = text.Replace(word, replacment);

            Console.WriteLine(censored);
            Console.Write("Censored " + word + " " + count + " times.");
        }
    }
}
