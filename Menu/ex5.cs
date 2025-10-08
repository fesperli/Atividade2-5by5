int escolha = 0;

while (escolha < 4)
{
    Console.WriteLine("Escolha a opção desejada: ");
    Console.WriteLine("1 - Soma ");
    Console.WriteLine("2 - Sub ");
    Console.WriteLine("3 - Multi ");
    Console.WriteLine("4 - Sair ");
    escolha = int.Parse(Console.ReadLine());

    int a = 0;
    int b = 0;

    switch (escolha)
    {
        case 1:
            Console.WriteLine("Digite dois numeros: ");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            Console.WriteLine($"A soma é {a + b}");
            break;

        case 2:
            Console.WriteLine("Digite dois numeros: ");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            Console.WriteLine($"A sub é {a - b}");
            break;

        case 3:
            Console.WriteLine("Digite dois numeros: ");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            Console.WriteLine($"A multi é {a * b}");
            break;

        default:
            break;



    }
}