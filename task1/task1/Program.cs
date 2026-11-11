using System;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;
//1ci algo
/*Console.Write("Ədədi daxil edin: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Ədədi daxil edin: ");
int b = int.Parse(Console.ReadLine());
int sum = a + b;
Console.WriteLine("Nəticə: " + sum);
*/

//2ci algo
/*Console.Write("Uzunluq daxil edin: ");
double a = double.Parse(Console.ReadLine());
Console.Write("Eni daxil edin: ");
double b = double.Parse(Console.ReadLine());
double perimetr = 2 * (a + b);
Console.WriteLine("Nəticə: " + perimetr);
double sahe = a * b;
Console.WriteLine("Nəticə: " + sahe);
*/

//3cu algo
/*Console.Write("Üçrəqəmli ədədi daxil edin: ");
int a = int.Parse(Console.ReadLine());
int x = a / 100;
int c = a % 100;
int y = c / 10; 
int z = c % 10;
int sum = x + y + z;
Console.WriteLine("Ədədin rəqəmləri cəmi: " + sum);
*/

//4cu algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
if (n % 3 == 0 && n % 7 == 0) 
{ 
    Console.WriteLine("Ədəd həm 3-ə həm də 7-yə bölünür"); 
}
else
{ 
    Console.WriteLine("Ədəd nə 3-ə nə də 7-yə bölünmür"); 
}
*/

//5ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
Console.Write("Ədədi daxil edin: ");
int m = int.Parse(Console.ReadLine());
if (n%2==0 && m%2==0)
{ 
    Console.WriteLine(a+b); 
}
else {  
    Console.WriteLine("Hər iki ədəd cüt deyil"); 
}
*/

//6ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
Console.Write("Ədədi daxil edin: ");
int m = int.Parse(Console.ReadLine());
int say = 0;
for (int i = n + 1; i < m; i++)
{
    if (i % 2==1)
    {
    say++;
}
}
Console.WriteLine(say);
*/

//7ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
if (n % 2 == 0 && n % 5 == 0) 
{ 
    Console.WriteLine("Ədəd həm 2-yə həm də 5-ə bölünür"); 
}
else
{ 
    Console.WriteLine("Ədəd nə 2-yə nə də 5-ə bölünmür"); 
}
*/

//8ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
Console.Write("Ədədi daxil edin: ");
int m = int.Parse(Console.ReadLine());
if (n % 2 == 1 && m % 2 == 1)
{ 
    Console.WriteLine(n * m); 
}
else { 
    Console.WriteLine("Hər iki ədəd tek deyil"); 
}
*/

//9cu algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
Console.Write("Ədədi daxil edin: ");
int m = int.Parse(Console.ReadLine());
int sum= 0;
for (int i = n + 1; i < m; i++)
    if (i % 2 == 0)
    {
        sum=sum + i;

    }
Console.WriteLine(sum); 
*/

//10cu algo
/*Console.Write("Qiyməti daxil edin: ");
double qiymet = double.Parse(Console.ReadLine());
Console.Write("Pulu daxil edin: ");
double pul = double.Parse(Console.ReadLine());
if ( qiymet > pul )
{ 
    Console.WriteLine("Çatmır: " + (qiymet -pul)); 
}
else {  
    Console.WriteLine("Qalıq: " + (pul - qiymet)); 
}
*/

//11ci algo
/*Console.Write("Yaş daxil edin: ");
int yash = int.Parse(Console.ReadLine());
if (yash < 12)
{ Console.WriteLine("Bilet qiyməti 5 manatdır"); }
else
{
    Console.WriteLine("Bilet qiyməti 8 manatdır");
}
*/

//12ci algo
/*Console.Write("Bal daxil edin: ");
int bal = int.Parse(Console.ReadLine());
if (bal>=51)
{ 
    Console.WriteLine("Keçdi"); 
}
else
{
    Console.WriteLine("Kəsildi");
} 
*/

//13cu algo
/*Console.Write("Sifariş məbləğini daxil edin: ");
int price = int.Parse(Console.ReadLine());
if (price >= 50)
{
    Console.WriteLine("Çatdırılma pulsuzdur, məbləğ: " + price);
}
else
{
    Console.WriteLine("Sifariş məbləği: " + (price =price+5));
}
*/

//14cu algo
/*Console.Write("Ədədi daxil edin: ");
int a = int.Parse(Console.ReadLine());
if (a > 0)
{
    Console.WriteLine("Ədəd müsbətdir");
}
else if (a< 0)
{
    Console.WriteLine("Ədəd mənfidir");
}
else
{
    Console.WriteLine("Ədəd 0-dır");
}
*/

//15ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
if (n <= 0)
{
    Console.WriteLine("Müsbət ədəd daxil edin");
}
else
{
    for(int i = 1; i <= n; i++)
    {
        Console.WriteLine(i);
    }
}
*/

//16ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
int sum = 0;
if (n <= 0)
{
    Console.WriteLine("Müsbət ədəd daxil edin");
}
else
{
    for (int i = 1; i <= n; i++)
    {
        sum=sum+i;
    }
}
Console.WriteLine(sum);
*/

//17ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
int result = 1;
for (int i = 1; i <=10; i++)
{
    Console.WriteLine(result=n*i);
}
*/

//18ci algo
/*Console.Write("1ci gün üçün səhifə sayını daxil edin: ");
int day1 = int.Parse(Console.ReadLine());
Console.Write("2ci gün üçün səhifə sayını daxil edin: ");
int day2 = int.Parse(Console.ReadLine());
Console.Write("3cü gün üçün səhifə sayını daxil edin: ");
int day3 = int.Parse(Console.ReadLine());
Console.Write("4cü gün üçün səhifə sayını daxil edin: ");
int day4 = int.Parse(Console.ReadLine());
Console.Write("5ci gün üçün səhifə sayını daxil edin: ");
int day5 = int.Parse(Console.ReadLine());
Console.Write("6cı gün üçün səhifə sayını daxil edin: ");
int day6 = int.Parse(Console.ReadLine());
Console.Write("7ci gün üçün səhifə sayını daxil edin: ");
int day7 = int.Parse(Console.ReadLine());
int sum = 0;
sum = day1 + day2 + day3 + day4 + day5+ day6 +day7;
Console.WriteLine("Həftə ərzində oxunan səhifə sayı: " + sum);
*/
//və ya
/*int sum = 0;
for (int i = 1; i <= 7; i++)
{
    Console.Write("Gün " + i + ": ");
    int sehife = int.Parse(Console.ReadLine());
    sum = sum + sehife;
}
Console.WriteLine("Həftə ərzində oxunan səhifə sayı: " + sum);
*/

//19cu algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
if (n <= 0)
{
    Console.WriteLine("Müsbət ədəd daxil edin");
}
else
{
     for(int i = n; i >=1 ; i--)
    {
        Console.WriteLine(i);
    }
}
*/

//20ci algo
/*Console.Write("Tələbə sayını daxil edin: ");
int say = int.Parse(Console.ReadLine());
int kecen = 0;
int kesilen = 0;
for(int i = 1; i <= say; i++)
{
    Console.Write("Tələbə " + i + ":");
    int bal = int.Parse(Console.ReadLine());
    if (bal >= 51)
    {
        kecen++;
    }
    else
    {
       kesilen++;
    }
}
Console.WriteLine("Keçən tələbə sayı: " + kecen);
Console.WriteLine("Kəsilən tələbə sayı: " + kesilen);
*/

//21ci algo
/*Console.Write("Ədad sayını daxil edin: ");
int say = int.Parse(Console.ReadLine());
int sum = 0;
for (int i = 1; i <= say; i++)
{
    Console.Write("Ədəd " + i + ":");
    int eded = int.Parse(Console.ReadLine());
    if (eded % 2 == 0)
    {
       sum=sum+eded;
    }
}
Console.WriteLine("Müsbət ədədlərin cəmi:" + sum);
*/

//22ci algo
/*Console.Write("Ədəd sayını daxil edin: ");
int say = int.Parse(Console.ReadLine());
int max = 0;
for (int i = 1; i <= say; i++)
{
    Console.Write("Ədəd " + i + ": ");
    int eded = int.Parse(Console.ReadLine());
    
    if (i == 1)
    {
        max = eded;
    }
    else if (eded > max)
    {
        max = eded;
    }
}
Console.WriteLine("Ən böyük ədəd: " + max);
*/

//23cu algo
/*int sum = 0;
int say = 0;
while (sum < 100)
{
    Console.Write("Ədədi daxil edin: ");
    int eded = int.Parse(Console.ReadLine());
    if (eded > 0)
    {
        sum = sum + eded;
        say++;
    }
    else
    {
        Console.WriteLine("Sıfır və mənfi ədəd qəbul edilmir");
    }
}

Console.WriteLine("Yekun cəm: " + sum);
Console.WriteLine("Qəbul edilən ədədlərin sayı: " + say);
*/

//24cu algo
/*for (int i = 1; i <= 3; i++)
{
    Console.Write("Şifrəni daxil edin (cəhd " + i + "): ");
    string sifre = Console.ReadLine();

    if (sifre == "Code123")
    {
        Console.WriteLine("Giriş uğurludur");
        break;
    }
    else if (i == 3)
    {
        Console.WriteLine("Giriş bloklandı");
    }
    else
    {
        Console.WriteLine("Yanlış şifrə, yenidən cəhd edin");
    }
}
*/

//25ci algo
/*Console.Write("Ədədi daxil edin: ");
int a = int.Parse(Console.ReadLine());
int rev = 0;
while (a != 0)
{
    int b = a % 10;
    rev = rev * 10 + b;
    a = a / 10;
}
Console.WriteLine(rev);
*/

//26ci algo
/*Console.Write("Ədədi daxil edin: ");
int n = int.Parse(Console.ReadLine());
int a = 0;
int b = 1;
for (int i  = 1; i <= n; i++)
{
    Console.WriteLine(a);
    int c = a + b;
    a = b;
    b = c;
}
*/

