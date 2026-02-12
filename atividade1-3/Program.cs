Console.WriteLine("==========Bem vindo a verificação da media de alunos==========");
Console.Write("Digita o nome do aluno: ");
string aluno = Console.ReadLine();
Console.WriteLine("Agora digite uma por uma das notas dele");
Console.Write("Digite a primeira nota: ");
int nota1 = int.Parse(Console.ReadLine());
Console.Write("Digite a segunda nota: ");
int nota2 = int.Parse(Console.ReadLine());
Console.Write("Digite a terceira nota: ");
int nota3 = int.Parse(Console.ReadLine());
int media = (nota1 + nota2 + nota3) / 3;
Console.WriteLine($"A media de {aluno} é {media}");
if (media > 5)
{
    Console.WriteLine($"{aluno} Passou!");
}
else
{
    Console.WriteLine($"{aluno} Reprovou!");
}