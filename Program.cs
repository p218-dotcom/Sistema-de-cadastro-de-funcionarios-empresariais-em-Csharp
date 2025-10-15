using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        List<string> funcionarios = new List<string>();
        int escolha;
        do
        {
            Console.WriteLine("=====-Bem-Vindo ao ECE (Sistema de cadastro de funcionario empresarial)-=====");
            Console.WriteLine("| 1. Cadastrar funcionario novo                                             |");
            Console.WriteLine("| 2. Remover funcionario existente                                          |");
            Console.WriteLine("| 3. Listar funcionarios existentes                                         |");
            Console.WriteLine("| 4. Sair                                                                   |");
            Console.WriteLine("=============================================================================");
            escolha = int.Parse(Console.ReadLine()!);
            switch (escolha)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Digite o nome do funcionario novo (Recomendado XXX[Cargo XXX]: )");
                    Console.WriteLine("");
                    Console.Write(">> ");
                    string funcionarionovo = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(funcionarionovo))
                    {                        
                        Console.Clear();
                        Console.WriteLine("Nenhum funcionario foi adicionado.");
                        Console.Write("Pressione qualquer tecla para voltar ()");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }

                    funcionarios.Add(funcionarionovo);
                    Console.Clear();
                    Console.WriteLine("Funcionario: " + funcionarionovo + " Foi adicionado com sucesso!");
                    Console.WriteLine("");
                    Console.Write("Pressione qualquer tecla para voltar ()");
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("Digite o nome do funcionario a ser removido: ");
                    Console.WriteLine("");
                    foreach (string funcionariolistforremove in funcionarios)
                    {
                        Console.WriteLine("Funcionarios ja existentes: ");
                        Console.WriteLine(" - " + funcionariolistforremove);
                        Console.WriteLine("");
                    }
                    Console.Write(">> ");
                    string funcionarioremover = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(funcionarioremover))
                    {
                        Console.WriteLine("Nenhum funcionario foi removido.");
                        Console.Write("Pressione qualquer tecla para voltar ()");
                        Console.Clear();
                        break;
                    }
                    else if (!funcionarios.Any())
                    {
                        Console.Clear();
                        Console.WriteLine("Nenhum funcionario foi adicionado até o momento");
                        Console.WriteLine("");
                        Console.WriteLine("Pressione qualquer tecla para voltar ()");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }

                    funcionarios.Remove(funcionarioremover);
                    Console.Clear();
                    Console.WriteLine("Funcionario: " + funcionarioremover + " Foi removido com sucesso!");
                    Console.WriteLine("");
                    Console.Write("Pressione qualquer tecla para voltar ()");
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case 3:
                    Console.Clear();

                    Console.WriteLine("Lista de todos os funcionarios cadastrados: ");

                    if (!funcionarios.Any())
                    {
                        Console.Clear();
                        Console.WriteLine("Ainda não possui nenhum funcionario cadastrado.");
                        Console.WriteLine("");
                        Console.Write("Pressione qualquer tecla para voltar ()");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }

                    foreach (string funcionariostotal in funcionarios)
                    {
                        Console.WriteLine(" - " + funcionariostotal);
                        Console.WriteLine("");
                        Console.Write("Pressione qualquer tecla para voltar ()");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }

                    break;

                case 4:
                    Console.Clear();
                    break;
            }

        } while (escolha != 4);
    }
}