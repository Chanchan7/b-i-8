using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string str, str2, sub, insertStr;

        Console.Write("Nhap chuoi chinh: ");
        str = Console.ReadLine();

        // 1. In chuoi
        Console.WriteLine("\n1. Chuoi vua nhap:");
        Console.WriteLine(str);

        // 2. Do dai chuoi
        int len = 0;
        foreach (char c in str)
            len++;
        Console.WriteLine("\n2. Do dai chuoi: " + len);

        // 3. Tach ky tu
        Console.WriteLine("\n3. Cac ky tu:");
        foreach (char c in str)
            Console.WriteLine(c);

        // 4. Dao nguoc chuoi
        Console.Write("\n4. Chuoi dao nguoc: ");
        for (int i = str.Length - 1; i >= 0; i--)
            Console.Write(str[i]);

        // 5. Dem so tu
        string[] words = str.Split(' ');
        Console.WriteLine("\n\n5. So tu: " + words.Length);

        // 6. So sanh 2 chuoi
        Console.Write("\n6. Nhap chuoi thu 2: ");
        str2 = Console.ReadLine();

        bool equal = true;

        if (str.Length != str2.Length)
            equal = false;
        else
        {
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] != str2[i])
                {
                    equal = false;
                    break;
                }
            }
        }

        Console.WriteLine(equal ? "Hai chuoi bang nhau" : "Hai chuoi khac nhau");

        // 7. Dem chu cai, chu so, ky tu dac biet
        int alpha = 0, digit = 0, special = 0;

        foreach (char c in str)
        {
            if (char.IsLetter(c))
                alpha++;
            else if (char.IsDigit(c))
                digit++;
            else
                special++;
        }

        Console.WriteLine("\n7. Chu cai: " + alpha);
        Console.WriteLine("Chu so: " + digit);
        Console.WriteLine("Ky tu dac biet: " + special);

        // 8. Dem nguyen am va phu am
        int vowel = 0, consonant = 0;

        foreach (char c in str.ToLower())
        {
            if (char.IsLetter(c))
            {
                if ("aeiou".Contains(c))
                    vowel++;
                else
                    consonant++;
            }
        }

        Console.WriteLine("\n8. Nguyen am: " + vowel);
        Console.WriteLine("Phu am: " + consonant);

        // 9. Kiem tra chuoi con
        Console.Write("\n9. Nhap chuoi con: ");
        sub = Console.ReadLine();

        if (str.Contains(sub))
            Console.WriteLine("Chuoi con ton tai");
        else
            Console.WriteLine("Chuoi con khong ton tai");

        // 10. Vi tri chuoi con
        Console.WriteLine("\n10. Vi tri dau tien: " + str.IndexOf(sub));

        // 11. Kiem tra ky tu
        Console.Write("\n11. Nhap 1 ky tu: ");
        char ch = Convert.ToChar(Console.ReadLine());

        if (char.IsLetter(ch))
        {
            if (char.IsUpper(ch))
                Console.WriteLine("Chu hoa");
            else
                Console.WriteLine("Chu thuong");
        }
        else
        {
            Console.WriteLine("Khong phai chu cai");
        }

        // 12. Dem so lan xuat hien chuoi con
        int count = 0;
        int pos = 0;

        while ((pos = str.IndexOf(sub, pos)) != -1)
        {
            count++;
            pos += sub.Length;
        }

        Console.WriteLine("\n12. So lan xuat hien: " + count);

        // 13. Chen chuoi
        Console.Write("\n13. Nhap chuoi can chen: ");
        insertStr = Console.ReadLine();

        int p = str.IndexOf(sub);

        if (p != -1)
            str = str.Insert(p, insertStr);

        Console.WriteLine("Chuoi sau khi chen:");
        Console.WriteLine(str);

        Console.ReadKey();
    }
}