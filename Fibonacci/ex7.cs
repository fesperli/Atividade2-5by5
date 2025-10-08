int posicoes = 0, aux1 = 0, aux2 = 1, numeroAtual = 0;

Console.WriteLine("Informe a quantidade de numeros da sequência: ");
posicoes = int.Parse(Console.ReadLine()!);

if (posicoes >= 1)
{
    for (int i = 0; i < posicoes; i++)
    {
        Console.WriteLine("Posição: " + (i + 1) + ": " + numeroAtual);
        aux1 = aux2;
        aux2 = numeroAtual;
        numeroAtual = aux1 + aux2;
    }
}
else
{
    Console.WriteLine("Por favor, insira um número maior ou igual a 1.");
}