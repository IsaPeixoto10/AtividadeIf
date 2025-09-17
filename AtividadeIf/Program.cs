Console.WriteLine("Digite sua idade:");
int idade = int.Parse(Console.ReadLine());

Console.WriteLine("Digite seu sexo (M/F):");
string sexo = Console.ReadLine().ToUpper();

Console.WriteLine("Você possui ingresso? (true/false):");
bool ingresso = bool.Parse(Console.ReadLine());

if ((ingresso && idade >= 18) || (sexo == "F" && idade >= 18))
{
    Console.WriteLine("Pode entrar na balada!");
}
else
{
    Console.WriteLine("Não pode entrar na balada.");
}

//-ex2-//
Console.WriteLine("Digite sua idade:");
int idades = int.Parse(Console.ReadLine());

Console.WriteLine("Você é estudante? (true/false):");
bool estudante = bool.Parse(Console.ReadLine());

if (idade < 12 || estudante || idade > 60)
{
    Console.WriteLine("Paga meia entrada.");
}
else
{
    Console.WriteLine("Paga entrada inteira.");
}

//-ex3-//
Console.WriteLine("Digite sua idade:");

int v = int.Parse(Console.ReadLine());
Console.WriteLine("Você possui assinatura? (true/false):");
bool assinatura = bool.Parse(Console.ReadLine());

if ((assinatura && idade > 16) || (!assinatura && idade > 18))
{
    Console.WriteLine("Pode jogar!");
}
else
{
    Console.WriteLine("Acesso negado.");
}

//-ex4-//
Console.WriteLine("Digite a primeira nota:");
double n1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a segunda nota:");
double n2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a terceira nota:");
double n3 = double.Parse(Console.ReadLine());

double media = (n1 + n2 + n3) / 3;

Console.WriteLine($"\nMédia final = {media:F2}");

if (media >= 7)
{
    Console.WriteLine("Aluno aprovado!");
}
else if (media >= 5)
{
    Console.WriteLine("Aluno em recuperação.");
}
else
{
    Console.WriteLine("Aluno reprovado.");
}