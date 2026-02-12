Console.WriteLine("Gostaria de descobrir como seria o garu que voce esta agora outra escala termografica?");
Console.Write("Digite o grau que voce esta agora: ");
int c = int.Parse(Console.ReadLine());

Console.WriteLine("Agora escolha para qual escala vai converter");
Console.WriteLine("1 - Fahrenheit");
Console.WriteLine("2 - Kelvin");
Console.WriteLine("-------------");
int option = int.Parse(Console.ReadLine());

Console.Write("O resultado é: ");
switch (option)

{
    case 1:
        Console.WriteLine($"Esse é seu grau em escala Fahrenheit: {c * 1.8 + 32}");
        Console.Write("A formula usada foi F = C * 1.8 + 32");
        break;
    case 2:
        Console.WriteLine($"Esse é seu grau em escala Kelvin: {c + 273.15}");
        Console.Write("A formula usada foi K = C + 273.15");
        break;
}