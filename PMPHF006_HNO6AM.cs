using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        Console.WriteLine(MinimalisCsereSzam(s));
    }

    static int MinimalisCsereSzam(string s)
    {
        string[] splitString = s.Split(',');
        int[] sLista = new int[splitString.Length];
        for (int i = 0; i < splitString.Length; i++)
        {
            sLista[i] = Convert.ToInt32(splitString[i]);
        }

        int nullaDarabszam = 0;
        for (int i = 0; i < sLista.Length; i++)
        {
            if (sLista[i] == 0) nullaDarabszam++;
        }

        int szuksegesCsereszam = 0;
        for (int i = 0; i < nullaDarabszam; i++)
        {
            szuksegesCsereszam += sLista[i];
        }
        return szuksegesCsereszam;
    }
}
