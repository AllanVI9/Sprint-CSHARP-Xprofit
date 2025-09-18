using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var service = new ItemService();
        bool sair = false;

        while (!sair)
        {
            Console.Clear();
            Console.WriteLine("Bem vindo ao Xprofit, Guia de investimento de acordo com seu perfil!");
            Console.WriteLine("1 - Gerenciar usuário");
            Console.WriteLine("2 - Acessar Guia de Investimento");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    await GerenciarUsuario(service);
                    break;

                case "2":
                    await GuiaInvestimento(service);
                    break;

                case "3":
                    sair = true;
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static async Task GerenciarUsuario(ItemService service)
    {
        bool voltar = false;

        while (!voltar)
        {
            Console.Clear();
            Console.WriteLine("1 - Criar novo investidor");
            Console.WriteLine("2 - Listar investidores");
            Console.WriteLine("3 - Atualizar investidor");
            Console.WriteLine("4 - Deletar Investidor");
            Console.WriteLine("5 - Voltar");
            Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o nome do novo usuário: ");
                    var nomeCreate = Console.ReadLine();

                    Console.Write("Digite o perfil (Conservador, Moderado, Agressivo): ");
                    var perfilCreate = Console.ReadLine();

                    Console.Write("Digite o saldo (ex: R$20.000): ");
                    var saldoCreate = Console.ReadLine();

                    Console.Write("Digite a % investida em ações (ex: 40%): ");
                    var acoesCreate = Console.ReadLine();

                    Console.Write("Digite a % investida em renda fixa (ex: 40%): ");
                    var rendaFixaCreate = Console.ReadLine();

                    Console.Write("Digite a % investida em fundos imobiliários (ex: 20%): ");
                    var fundosCreate = Console.ReadLine();

                    var novoItem = new Item
                    {
                        name = nomeCreate!,
                        perfil = perfilCreate!,
                        saldo = saldoCreate!,
                        acoes = acoesCreate!,
                        rendaFixa = rendaFixaCreate!,
                        fundos = fundosCreate!
                    };

                    var criado = await service.CreateAsync(novoItem);
                    Console.WriteLine($"Criado: {criado.id} - {criado.name}");
                    break;

                case "2":
                    var itens = await service.GetAllAsync();
                    Console.WriteLine("Itens:");
                    foreach (var item in itens)
                    {
                        Console.WriteLine($"ID: {item.id} | Nome: {item.name} | Perfil: {item.perfil} | Saldo: {item.saldo} | Ações: {item.acoes} | Renda Fixa: {item.rendaFixa} | Fundos: {item.fundos}");
                    }
                    break;

                case "3":
                    Console.Write("ID do usuário a atualizar: ");
                    var idAtualizar = Console.ReadLine();

                    Console.Write("Novo nome: ");
                    var nomeUpdate = Console.ReadLine();

                    Console.Write("Novo perfil (Conservador, Moderado, Agressivo): ");
                    var perfilUpdate = Console.ReadLine();

                    Console.Write("Novo saldo (ex: R$20.000): ");
                    var saldoUpdate = Console.ReadLine();

                    Console.Write("Nova % investida em ações (ex: 40%): ");
                    var acoesUpdate = Console.ReadLine();

                    Console.Write("Nova % investida em renda fixa (ex: 40%): ");
                    var rendaFixaUpdate = Console.ReadLine();

                    Console.Write("Nova % investida em fundos imobiliários (ex: 20%): ");
                    var fundosUpdate = Console.ReadLine();

                    var itemUpdate = new Item
                    {
                        id = idAtualizar,
                        name = nomeUpdate,
                        perfil = perfilUpdate,
                        saldo = saldoUpdate,
                        acoes = acoesUpdate,
                        rendaFixa = rendaFixaUpdate,
                        fundos = fundosUpdate
                    };

                    var atualizado = await service.UpdateAsync(itemUpdate.id, itemUpdate);
                    Console.WriteLine($"Atualizado: {atualizado.id} - {atualizado.name}");
                    break;

                case "4":
                    Console.Write("ID do usuário a remover: ");
                    var idRemover = Console.ReadLine();
                    await service.DeleteAsync(idRemover!);
                    Console.WriteLine("Usuário removido.");
                    break;

                case "5":
                    voltar = true;
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (!voltar)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }


    static async Task GuiaInvestimento(ItemService service)
    {
        Console.Clear();
        Console.Write("Digite o ID do usuário: ");
        var userId = Console.ReadLine();

        var usuario = await service.GetByIdAsync(userId!);

        if (usuario == null)
        {
            Console.WriteLine("Usuário não encontrado.");
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            return;
        }

        bool voltar = false;

        while (!voltar)
        {
            Console.Clear();
            Console.WriteLine($"Guia de Investimento - Usuário: {usuario.name}");
            Console.WriteLine($"Perfil: {usuario.perfil}");
            Console.WriteLine("1 - Consultar saldo");
            Console.WriteLine("2 - Visualizar carteira");
            Console.WriteLine("3 - Verificar guia de investimento por perfil de usuário");
            Console.WriteLine("4 - Voltar");
            Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.WriteLine($"Saldo do usuário {usuario.name}: {usuario.saldo}");
                    break;

                case "2":
                    Console.WriteLine($"Carteira do usuário {usuario.name}:");
                    Console.WriteLine($"- Ações: {usuario.acoes}");
                    Console.WriteLine($"- Renda fixa: {usuario.rendaFixa}");
                    Console.WriteLine($"- Fundos imobiliários: {usuario.fundos}");
                    break;

                case "3":
                    var dicas = DicasInvestimento.ObterDicasPorPerfil(usuario.perfil);
                    if (dicas != null)
                    {
                        Console.WriteLine($"\nDicas para o perfil {usuario.perfil}:");
                        foreach (var dica in dicas)
                        {
                            Console.WriteLine(dica);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Nenhuma dica disponível para este perfil.");
                    }
                    break;

                case "4":
                    voltar = true;
                    continue;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (!voltar)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

}