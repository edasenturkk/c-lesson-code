// Toplama
int sum = 5 + 3;
Console.WriteLine($"Toplam: {sum}");

//Fark
int a = 5;
int b = 3;

Console.WriteLine($"{a}-{b} = {a-b}");

//Çaprım
int c = a * b;
Console.WriteLine($"{a}*{b}= {c}");

//Bölme
int d = a / b;
var e = a / b;
Console.WriteLine($"D değişken tipi: {d.GetType()}");
Console.WriteLine($"{a}/{b}={d}");
Console.WriteLine($"E değişken tipi: {e.GetType()}");
Console.WriteLine($"{a}/{b}={e}");

//Arttırma
int increase = 5;
increase++;

//Azaltma
int decrease = 5;
decrease--;

Console.WriteLine($"Arttırma: {increase}");
Console.WriteLine($"Azaltma: {decrease}");

//Modüler Aritmetik bölümden kalan

int f = a % b;
Console.WriteLine($"Mod: {a}%{b}={f}");

Console.ReadKey();


