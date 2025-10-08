int palpite, sorteado;



Random aleatorio = new Random();
sorteado = aleatorio.Next(1, 51);

do
{
    Console.WriteLine("Informe o numero do palpite: ");
    palpite = int.Parse(Console.ReadLine()!);
    if (palpite < sorteado)
        Console.WriteLine("Errou! o palpite é menor que o nmr sorteado!");
    else if (palpite > sorteado)
        Console.WriteLine("Errou! o palpite é maior que o nmr sorteado!");

} while (palpite != sorteado);
Console.WriteLine("Parabéns, você acertou o número sorteado: " + sorteado);