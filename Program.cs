// See https://aka.ms/new-console-template for more information
using TasitFabrikasiDemo.Factory;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var fabrika = new SomutTasitFabrikasi();

Console.WriteLine(fabrika.TasitUret("araba"));
Console.WriteLine(new string('-', 40));
Console.WriteLine(fabrika.TasitUret("kamyon"));
Console.WriteLine(new string('-', 40));
Console.WriteLine(fabrika.TasitUret("motosiklet"));

