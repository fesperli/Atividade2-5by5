int num = 0;
int Pares = 0;
int Impares = 0;

for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Digite um numero inteiro: ");
    num = int.Parse(Console.ReadLine()!);

    if (num % 2 == 0)
    {
        Console.WriteLine("O numero é par!!");
        Pares++;
    }
    else
    {
        Console.WriteLine("O numero é impar!!");
        Impares++;
    }
}
Console.WriteLine("A quantidade de pares é: " + Pares);
Console.WriteLine($"A quantidade de pares é: {Impares}");