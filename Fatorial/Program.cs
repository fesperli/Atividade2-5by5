int num, total = 0;

Console.WriteLine("Informe o numero que quer saber o fatorial: ");
num = int.Parse(Console.ReadLine());

int fatorial = 1;

for (int i = 1; i <= num; i++)
{
    fatorial *= num;
}
Console.WriteLine($"O fatorial de {num} é {fatorial}");
