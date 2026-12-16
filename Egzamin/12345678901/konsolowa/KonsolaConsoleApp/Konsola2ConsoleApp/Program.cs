
uint a, b;

Console.WriteLine("Wprowadź a:");
a = uint.Parse(Console.ReadLine());
if (a < 0)
    return;

Console.WriteLine("Wprowadź b:");
b = uint.Parse(Console.ReadLine());
if (b < 0)
    return;

a = NWD(a, b);

Console.WriteLine($"Nwd = {a}");


uint NWD(uint a, uint b)
{
    while (a != b)
        if (a > b)
            a = a - b;
        else
            b = b - a;
    return a;
}