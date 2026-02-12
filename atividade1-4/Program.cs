Console.WriteLine("==========Bem-Vindo a CALCULADORA!!!==========");
Console.WriteLine("Digite 2 numeros: ");
Console.Write("O primeiro: ");
int num1 = int.Parse(Console.ReadLine());
Console.Write("O segundo: ");
int num2 = int.Parse(Console.ReadLine());

Console.WriteLine("Agora escolha a operação aritimetica");
Console.WriteLine("1 - Adição");
Console.WriteLine("2 - Subtração");
Console.WriteLine("3 - Multiplicação");
Console.WriteLine("4 - Divisão");
Console.WriteLine("-------------");
int option = int.Parse(Console.ReadLine());

Console.Write("O resultado é: ");
switch (option)
{
    case 1:
        Console.Write(num1 + num2);
        break;
    case 2:
        Console.Write(num1 - num2);
        break;
    case 3:
        Console.Write(num1 * num2);
        break;
    case 4:
        if (num2 != 0)
        {
            Console.Write(num1 / num2);
        }
        else
        {
            Console.Write("Não é possivel dividir algo por 0");
        }
        break;
}