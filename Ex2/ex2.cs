int num;
int soma = 0;

do
{
    Console.WriteLine("Digite um numero: (quando for negativo o programa para!)");
    num = int.Parse(Console.ReadLine());

    if (num >= 0)
    {
        soma += num;
        Console.WriteLine($"{soma}");
    }
} while (num >= 0);