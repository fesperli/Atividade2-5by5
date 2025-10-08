int num;
do
{
    Console.WriteLine("Digite um numero: ");
    num = int.Parse(Console.ReadLine());

    for (int i = num; i >= 0; i--)
    {
        Console.WriteLine($"{i}");
    }
} while (num >= 0);