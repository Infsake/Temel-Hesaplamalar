Console.WriteLine(new string('-', 30));
Console.WriteLine("Temel Hesaplama Programı");
Console.WriteLine(new string('-', 30));

Console.WriteLine("1. Sayıyı Giriniz:");
double sayi1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("2. Sayıyı Giriniz:");
double sayi2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("{0} + {1} = {2}", sayi1, sayi2, sayi1 + sayi2);
Console.WriteLine("{0} - {1} = {2}", sayi1, sayi2, sayi1 - sayi2);
Console.WriteLine("{0} * {1} = {2}", sayi1, sayi2, sayi1 * sayi2);
Console.WriteLine("{0} / {1} = {2}", sayi1, sayi2, sayi1 / sayi2);
Console.WriteLine("{0} % {1} = {2}", sayi1, sayi2, sayi1 % sayi2);



Console.WriteLine(Math.Pow(sayi1, sayi2));



double karekok1 = Math.Sqrt(sayi1);
double karekok2 = Math.Sqrt(sayi2);
Console.WriteLine("√{0} = {1}", sayi1, karekok1);
Console.WriteLine("√{0} = {1}", sayi2, karekok2);

Console.WriteLine(Math.PI);


Console.WriteLine(Math.Abs(sayi1));
Console.WriteLine(Math.Abs(sayi2));