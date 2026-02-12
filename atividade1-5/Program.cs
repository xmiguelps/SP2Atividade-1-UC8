Console.WriteLine("==========Bem-Vindo ao Conversor de Moedas!!!==========");
Console.Write("Digite quanto de dinheiro voce tem em R$: ");
int reais = int.Parse(Console.ReadLine());

Console.WriteLine("Agora escolha para qual voce vai converter");
Console.WriteLine("1 - Euro");
Console.WriteLine("2 - Dollar");
Console.WriteLine("3 - Iene");
Console.WriteLine("4 - Peso Argentino");
Console.WriteLine("-------------");
int option = int.Parse(Console.ReadLine());

Console.Write("O resultado é: ");
switch (option)

{
    case 1:
        Console.Write(reais / 0.16 + " Euros");
        break;
    case 2:
        Console.Write(reais / 5.18 + " Dolares");
        break;
    case 3:
        Console.Write(reais / 0.034 + " Ienes");
        break;
    case 4:
        Console.Write(reais / 0.0037 + " Pesos Argentinos");
        break;
}