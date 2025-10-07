using System;
using System.Collections.Generic;
using System.Linq;

class Jatekos
{
    private string _orszag;
    private int _lovesekSzama;
    private int _golokSzama;

    public Jatekos(string orszag, int lovesekSzama, int golokSzama)
    {
        _orszag = orszag;
        _lovesekSzama = lovesekSzama;
        _golokSzama = golokSzama;
    }

    public string Orszag { get { return _orszag; } }
    public int LovesekSzama { get { return _lovesekSzama; } }
    public int GolokSzama { get { return _golokSzama; } }
}

class Program
{
    static void Main(string[] args)
    {
        var line = Console.ReadLine();
        var parts = line.Split(' ');
        int.TryParse(parts[0], out int jatekosSzam);
        string orszagNev = parts[1];

        var jatekosok = Enumerable.Range(1, jatekosSzam).Select(index =>
        {
            var line = Console.ReadLine();
            var parts = line.Split(' ');
            if (parts.Length >= 3 && int.TryParse(parts[1], out int lovesSzam) && int.TryParse(parts[2], out int golSzam))
            {
                return new { Index = index, Jatekos = new Jatekos(parts[0], lovesSzam, golSzam) };
            }
            else
            {
                throw new FormatException("Invalid input format!");
            }
        }).ToDictionary(x => x.Index, x => x.Jatekos);

        //1 feladat
        Console.WriteLine("#");
        Console.WriteLine($"{jatekosok.Where(x => x.Value.GolokSzama >= 100).OrderBy(x => x.Key).Select(x => x.Key).DefaultIfEmpty(-1).First()}");

        //2 feladat
        Console.WriteLine("#");
        Console.WriteLine($"{jatekosok.Where(x => x.Value.Orszag == orszagNev && x.Value.LovesekSzama == jatekosok.Where(x => x.Value.Orszag == orszagNev).Select(x => x.Value.LovesekSzama).DefaultIfEmpty(-1).Max()).Select(x => x.Value.LovesekSzama).DefaultIfEmpty(-1).First()}");

        //3 feladat
        Console.WriteLine("#");
        Console.WriteLine($"{Enumerable.Range(4, jatekosok.Count - 3).FirstOrDefault(i => jatekosok[i].LovesekSzama != 0 && jatekosok[i].GolokSzama / (double)jatekosok[i].LovesekSzama > Math.Max(Math.Max(jatekosok[i - 1].LovesekSzama == 0 ? 0 : jatekosok[i - 1].GolokSzama / (double)jatekosok[i - 1].LovesekSzama, jatekosok[i - 2].LovesekSzama == 0 ? 0 : jatekosok[i - 2].GolokSzama / (double)jatekosok[i - 2].LovesekSzama), jatekosok[i - 3].LovesekSzama == 0 ? 0 : jatekosok[i - 3].GolokSzama / (double)jatekosok[i - 3].LovesekSzama)) switch { 0 => -1, var x => x }}");

        //4 feladat
        Console.WriteLine("#");
        Console.WriteLine($"{jatekosok.Select(x => x.Value.Orszag).GroupBy(x => x).OrderByDescending(x => x.Count()).ThenBy(y => jatekosok.First(x => x.Value.Orszag == y.Key).Key).First().Key}");
    }
}