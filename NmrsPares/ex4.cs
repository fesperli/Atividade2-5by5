int num;

Console.WriteLine("Digite um numero: ");
num = int.Parse(Console.ReadLine());

for (int i = 1; i < num; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine($"Os numeros são: {i}");
    }
}