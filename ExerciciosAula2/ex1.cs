int num = 0;



while (num < 1 || num > 10)
{
    Console.WriteLine("Digite um número entre 1 e 10: ");
    num = int.Parse(Console.ReadLine());
}
for (int i = 0; i <= 10; i++)
{
    Console.WriteLine($"{num * i}");
}