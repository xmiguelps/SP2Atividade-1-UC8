Console.WriteLine("Gostaria de descobrir como seria o garu que voce esta agora em Fahrenheit?");
Console.Write("Digite o grau que voce esta agora: ");
int c = int.Parse(Console.ReadLine());
Console.WriteLine($"Esse é seu grau em Fahrenheit: {c * 1.8 + 32}");