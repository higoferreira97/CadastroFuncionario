using CadastroFuncionario;
using System.Globalization;

int n;
int id;
string nome;
double salario;

while (true)
{
    Console.Write("Informe a quantidade de funcionários para cadastrar: ");

    if (int.TryParse(Console.ReadLine(), out n) && n > 0)
        break;
    Console.WriteLine("Valor informado é inválido\nTente novamente");
}

List<Funcionario> list = new List<Funcionario>();

for (int i = 0; i < n; i++)
{

    while (true)
    {
        Console.Write("Informe o Id: ");
        if (int.TryParse(Console.ReadLine(), out id) && id > 0)
            break;
        Console.WriteLine("Valor informado é inválido\nTente novamente");
    }


    while (true)
    {
        Console.Write("Informe o Nome: ");
        nome = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nome))
            break;
        Console.WriteLine("Nome informado é inválido\nTente novamente");
    }


    while (true)
    {
        Console.Write("Informe o salário: ");
        if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out salario) && salario > 0 && salario != null)
            break;
        Console.WriteLine("Valor informado é inválido\nTente novamente");

    }

    list.Add(new Funcionario(id, nome, salario));
}
Console.Clear();



foreach (var f in list)
{
    Console.WriteLine($"Dados atualizados:\n{f}");
}
Console.WriteLine("----------------------------------");

Console.Write("Quer aumentar o salário de um Funcionário? S/N: ");

string resposta;

while (true)
{
    resposta = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(resposta))
    {
        if (resposta.ToUpper() == "S")
        {
            Console.Write("Informe o Id que vai receber o aumento: ");
            Funcionario aumento = null;
            while (true)
            {

                if (int.TryParse(Console.ReadLine(), out int idAumento))
                {
                    aumento = list.Find(x => x.Id == idAumento);

                    if (aumento != null)
                    {
                        break;
                    }

                    else
                    {
                        Console.WriteLine($"Nenhum funcionário encontrado com o id: {idAumento}");
                        Console.Write("Informe o Id que vai receber o aumento: ");
                    }
                }

                else
                {
                    Console.WriteLine("Id inválido\nTente novamente com um Id válido: ");
                }
            }



            double porcentagem;
            while (true)
            {
                Console.Write("Informe a porcentagem de aumento: ");
                if (double.TryParse(Console.ReadLine(), out porcentagem) && porcentagem > 0)
                    break;
                Console.WriteLine("--------------------------");
                Console.WriteLine("Valor inválido: ");
            }
            aumento.AumentoSalario(porcentagem);


            foreach (var f in list)
            {
                Console.WriteLine($"Dados atualizados:\n{f}");
            }
        }

        else
        {
            foreach (var f in list)
            {
                Console.WriteLine($"Dados atualizados:\n{f}");
            }
        }
    }

}

