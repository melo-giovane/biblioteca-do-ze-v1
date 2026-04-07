//GUSTAVO DECKER COUTO
//GIOVANE MELO
using Biblioteca;

internal class Program
{
    static List<Livro> livros = new List<Livro>();

    static short ExibirMenu(List<string> opcoes)
    {
        short opcaoEscolhida;

        while (true)
        {
            Console.WriteLine("\nDigite o numero da sua opção");

            for (int i = 0; i < opcoes.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {opcoes[i]}");
            }

            Console.Write("Escolha uma opção: ");

            if (!short.TryParse(Console.ReadLine(), out opcaoEscolhida))
            {
                Console.WriteLine("Digite um número válido.");
                continue;
            }

            if (opcaoEscolhida < 1 || opcaoEscolhida > opcoes.Count)
            {
                Console.WriteLine("Opção fora do intervalo.");
                continue;
            }

            return opcaoEscolhida;
        }
    }

    static void Main(string[] args)
    {
        Menu menu = new Menu();
        while (true)
        {
            short opcao = ExibirMenu(menu.MenuLeitor());

            switch (opcao)
            {
                case 1:
                    //Cadastrar leitor
                    Leitor novoLeitor = new Leitor();

                    Console.WriteLine("\n---Cadastro de Leitor---");

                    while (true) //Validação do CPF para garantir que o identificador tenha exatamente 11 dígitos
                    {
                        Console.Write("Digite o CPF do leitor (11 dígitos, sem pontuação): ");
                        string cpfDigitado = Console.ReadLine();
                        try
                        {
                            novoLeitor.cpf = cpfDigitado;

                            if (novoLeitor.cpf != string.Empty)
                                break;
                            Console.WriteLine("CPF Inválido! O identificador deve ter exatamente 11 números.");
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                    }

                    while (true)
                    {
                        Console.Write("Digite o nome do leitor: ");
                        string entrada = Console.ReadLine();
                        novoLeitor.nome = entrada;

                        if (novoLeitor.nome != string.Empty)
                            break;
                        Console.WriteLine("O nome não pode estar vazio!");
                    }

                    while (true)
                    {
                        Console.Write("Digite a idade do leitor: ");
                        byte.TryParse(Console.ReadLine(), out byte idadeInserida);
                        novoLeitor.idade = idadeInserida;

                        if (novoLeitor.idade > 0)
                            break;
                        Console.WriteLine("Insira um valor válido.");
                    }

                    while (true)
                    {
                        Console.Write("Digite o contato do leitor (xx xxxxx-xxxx): ");
                        string contatoDigitado = Console.ReadLine();
                        novoLeitor.contato = contatoDigitado;

                        if (novoLeitor.contato != string.Empty)
                            break;
                        Console.WriteLine("Contato escrito de forma errada.");
                    }

                    Leitor.leitores.Add(novoLeitor);
                    Console.WriteLine("Leitor cadastrado com sucesso!");
                    break;

                case 2:
                    //Listar todos os leitores
                    Console.WriteLine(Leitor.ListarLeitores(Leitor.leitores));
                    break;

                case 3:
                    //Exibir leitor específico
                    Console.WriteLine("Exibir leitor específico:");
                    Console.WriteLine("Digite o cpf do leitor que deseja exibir:");
                    string cpfLeitor = Console.ReadLine();
                    Leitor? leitor = Leitor.leitores.Find(x => x.cpf == cpfLeitor);
                    if (leitor! != null)
                    {
                        Console.WriteLine(leitor.ExibirDetalhes());
                    }
                    break;

                case 4:
                    Console.WriteLine("Editar leitor");
                    Console.WriteLine("Digite o cpf do leitor que deseja editar:");
                    string leitorEditar = Console.ReadLine();
                    Leitor? editar = Leitor.leitores.Find(x => x.cpf == leitorEditar);
                    if (editar! != null)
                    {
                        Console.WriteLine("Digite o que deseja alterar:");
                        Console.WriteLine("1 - Nome");
                        Console.WriteLine("2 - Idade");
                        Console.WriteLine("3 - Contato");
                        byte opcaoEditar = byte.TryParse(Console.ReadLine(), out byte result) ? result : (byte)0;

                        string novoValor = "";
                        switch (opcaoEditar)
                        {
                            case 1:
                                Console.WriteLine("Digite o novo nome:");
                                novoValor = Console.ReadLine();
                                break;
                            case 2:
                                Console.WriteLine("Digite a nova idade:");
                                novoValor = Console.ReadLine();
                                break;
                            case 3:
                                Console.WriteLine("Digite o novo contato:");
                                novoValor = Console.ReadLine();
                                break;
                        }

                        string resultadoEditar = editar.editarLeitor(opcaoEditar, novoValor);
                        Console.WriteLine(resultadoEditar);
                    }
                    break;

                case 5:
                    Console.WriteLine("Excluir leitor");
                    Console.WriteLine("Digite o cpf do leitor que deseja excluir:");
                    string cpfExcluir = Console.ReadLine();
                    Leitor? excluir = Leitor.leitores.Find(x => x.cpf == cpfExcluir);
                    if (excluir! != null)
                    {
                        Leitor.leitores.Remove(excluir);
                        Console.WriteLine("Leitor excluído com sucesso!");
                    }
                    break;

                case 6:
                    Console.WriteLine("Digite o cpf do leitor");
                    string dono = Console.ReadLine();
                    Leitor? donoLeitor = Leitor.leitores.Find(x => x.cpf == dono);
                    if (donoLeitor! != null)
                    {
                        Console.WriteLine("Incluir livro");
                        Console.WriteLine("\n--- Cadastro de Livro ---");

                        Console.Write("ISBN: ");
                        string isbn = Console.ReadLine() ?? "";

                        Console.Write("Título: ");
                        string titulo = Console.ReadLine() ?? "";

                        Console.Write("Subtítulo: ");
                        string subTitulo = Console.ReadLine() ?? "";

                        Console.Write("Escritor: ");
                        string escritor = Console.ReadLine() ?? "";

                        Console.Write("Editora: ");
                        string editora = Console.ReadLine() ?? "";

                        Console.Write("Gênero: ");
                        string genero = Console.ReadLine() ?? "";

                        Console.Write("Ano de Publicação: ");
                        int.TryParse(Console.ReadLine(), out int ano);

                        Console.Write("Tipo da Capa: ");
                        string capa = Console.ReadLine() ?? "";

                        Console.Write("Número de Páginas: ");
                        int.TryParse(Console.ReadLine(), out int paginas);

                        Livro novoLivro = new Livro().CadastroLivro(isbn, titulo, subTitulo, escritor, editora, genero, ano, capa, paginas);
                        donoLeitor.LivrosLeitor.Add(novoLivro);
                        Console.WriteLine("Livro cadastrado com sucesso!");
                    }
                    break;

                case 7:
                    Console.WriteLine("Editar livro");
                    Console.WriteLine("Digite o cpf do leitor que possui o livro:");
                    string cpfPropietario = Console.ReadLine();
                    Leitor? proprietario = Leitor.leitores.Find(x => x.cpf == cpfPropietario);
                    if (proprietario! != null)
                    {
                        Console.WriteLine("Digite o título do livro que deseja editar:");
                        string tituloLivro = Console.ReadLine();
                        Livro? livroEditar = proprietario.LivrosLeitor.Find(x => x.Titulo == tituloLivro);
                        if (livroEditar! != null)
                        {
                            Console.WriteLine("Digite o que deseja alterar:");
                            Console.WriteLine("1 - Título");
                            Console.WriteLine("2 - Subtítulo");
                            Console.WriteLine("3 - Escritor");
                            Console.WriteLine("4 - Editora");
                            Console.WriteLine("5 - Gênero");
                            Console.WriteLine("6 - Ano de Publicação");
                            Console.WriteLine("7 - Tipo da Capa");
                            Console.WriteLine("8 - Número de Páginas");

                            if (!int.TryParse(Console.ReadLine(), out int opcaoLivro))
                            {
                                Console.WriteLine("Digite um número válido.");
                                break;
                            }

                            Console.Write("Novo valor: ");
                            string novoValorLivro = Console.ReadLine() ?? "";

                            string resultadoLivro = livroEditar.editarLivro(opcaoLivro, novoValorLivro);
                            if (resultadoLivro != "")
                            {
                                Console.WriteLine(resultadoLivro);
                            }
                            else
                            {
                                Console.WriteLine("Livro editado com sucesso!");
                            }
                        }
                    }
                    break;

                case 8:
                    Console.WriteLine("Doar livro");
                    Console.WriteLine("Digite o cpf do doador");
                    string cpfDoador = Console.ReadLine();
                    Leitor? doador = Leitor.leitores.Find(x => x.cpf == cpfDoador);
                    if (doador! != null)
                    {
                        Console.WriteLine("Digite o cpf do recebedor");
                        string cpfRecebedor = Console.ReadLine();

                        Console.WriteLine("Digite o nome do livro: ");
                        string livro2 = Console.ReadLine();

                        doador.DoarLivro(Leitor.leitores, cpfRecebedor, livro2);
                    }
                    break;

                case 9:
                    Console.WriteLine("Remover livro");
                    Console.WriteLine("Digite o cpf do leitor que possui o livro:");
                    string cpf3 = Console.ReadLine();
                    Leitor? proprietarioRemover = Leitor.leitores.Find(x => x.cpf == cpf3);
                    if (proprietarioRemover! != null)
                    {
                        Console.WriteLine("Digite o título do livro que deseja remover:");
                        string tituloLivro = Console.ReadLine();
                        Livro? livroRemover = proprietarioRemover.LivrosLeitor.Find(x => x.Titulo == tituloLivro);
                        if (livroRemover! != null)
                        {
                            proprietarioRemover.LivrosLeitor.Remove(livroRemover);
                            Console.WriteLine("Livro removido com sucesso!");
                        }
                    }
                    break;

                case 10:
                    Console.WriteLine("Procurar livro");
                    Console.WriteLine("Digite o título do livro que deseja procurar:");
                    string tituloProcurar = Console.ReadLine();
                    Console.WriteLine($"Título: {tituloProcurar} - Leitores:");
                    foreach (Leitor l in Leitor.leitores)
                    {
                        foreach (Livro livro in l.LivrosLeitor)
                        {
                            if (livro.Titulo == tituloProcurar)
                            {
                               Console.WriteLine($"- {l.nome} || CPF: {l.cpf} || Idade: {l.idade} || Contato: {l.contato}");
                            }
                            else
                            {
                                Console.WriteLine("Livro não encontrado.");
                            }
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            Console.WriteLine("\nDigite 0 para voltar ou qualquer outra tecla para continuar...");
            if (Console.ReadLine() == "0")
                break;
        }

        static void MenuLivro(Menu menu)
        {
            while (true)
            {
                short opcao = ExibirMenu(menu.MenuLivro());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Adicionar livro");
                        Console.WriteLine("\n--- Cadastro de Livro ---");

                        Console.Write("ISBN: ");
                        string isbn = Console.ReadLine() ?? "";

                        Console.Write("Título: ");
                        string titulo = Console.ReadLine() ?? "";

                        Console.Write("Subtítulo: ");
                        string subTitulo = Console.ReadLine() ?? "";

                        Console.Write("Escritor: ");
                        string escritor = Console.ReadLine() ?? "";

                        Console.Write("Editora: ");
                        string editora = Console.ReadLine() ?? "";

                        Console.Write("Gênero: ");
                        string genero = Console.ReadLine() ?? "";

                        Console.Write("Ano de Publicação: ");
                        int.TryParse(Console.ReadLine(), out int ano);

                        Console.Write("Tipo da Capa: ");
                        string capa = Console.ReadLine() ?? "";

                        Console.Write("Número de Páginas: ");
                        int.TryParse(Console.ReadLine(), out int paginas);

                        Livro novoLivro = new Livro().CadastroLivro(isbn, titulo, subTitulo, escritor, editora, genero, ano, capa, paginas);
                        livros.Add(novoLivro);
                        Console.WriteLine("Livro cadastrado com sucesso!");
                        break;

                    case 2:
                        Console.WriteLine("Listar livros");
                        break;

                    case 3:
                        Console.WriteLine("Editar livro");
                        break;

                    case 4:
                        Console.WriteLine("Remover livro");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine("\nDigite 0 para voltar ou qualquer outra tecla para continuar...");
                if (Console.ReadLine() == "0")
                    break;
            }
        }
    }
}