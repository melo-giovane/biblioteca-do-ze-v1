using Biblioteca;

internal class Program
{
    static List<Leitor> leitores = new List<Leitor>();

    static void Main(string[] args)
    {
        Menu menu = new Menu();
        bool rodando = true;

        while (rodando)
        {
            Console.Clear();
            try
            {
                short opcao = menu.MenuLeitor();

                switch (opcao)
                {
                    case 1: AdicionarLeitor(); break;
                    case 2: ListarTodosLeitores(); break;
                    case 3: ExibirLeitorEspecifico(); break;
                    case 4: EditarLeitor(); break;
                    case 5: ExcluirLeitor(); break;
                    case 6: IncluirLivroNoLeitor(); break;
                    case 7: EditarLivroNoLeitor(); break;
                    case 8: DoarLivro(); break;
                    case 9: RemoverLivroDoLeitor(); break;
                    case 10: ProcurarLivro(); break;
                    case 0: 
                        rodando = false; 
                        Console.WriteLine("Encerrando programa...");
                        break;
                    default: 
                        Console.WriteLine("Opção inválida."); 
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n[ERRO]: Você digitou texto onde deveria ser um número.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERRO]: {ex.Message}");
            }

            if (rodando)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    static void AdicionarLeitor()
    {
        Console.WriteLine("\n--- Adicionar Leitor ---");
        Console.Write("CPF (11 dígitos): ");
        string cpf = Console.ReadLine();
        
        if (leitores.Exists(l => l.Cpf == cpf)) 
            throw new Exception("Este CPF já está cadastrado no sistema.");

        Console.Write("Nome: ");
        string nome = Console.ReadLine();
        
        Console.Write("Idade: ");
        byte idade = byte.Parse(Console.ReadLine());
        
        Console.Write("Contato: ");
        string contato = Console.ReadLine();

        Leitor novo = new Leitor(cpf, nome, idade, contato);
        leitores.Add(novo);
        Console.WriteLine("Leitor cadastrado com sucesso!");
    }

    static void ListarTodosLeitores()
    {
        Console.WriteLine("\n--- Lista de Leitores ---");
        if (leitores.Count == 0) 
        {
            Console.WriteLine("Nenhum leitor cadastrado.");
            return;
        }

        foreach (var l in leitores)
        {
            Console.WriteLine($"Nome: {l.Nome} | CPF: {l.Cpf} | Livros: {l.LivrosLeitor.Count}");
        }
    }

    static void ExibirLeitorEspecifico()
    {
        Console.Write("Digite o CPF do leitor: ");
        string cpf = Console.ReadLine();
        Leitor l = leitores.Find(x => x.Cpf == cpf);

        if (l == null) throw new Exception("Leitor não encontrado.");

        Console.WriteLine("\n--- Detalhes do Leitor ---");
        Console.WriteLine($"Nome: {l.Nome}\nCPF: {l.Cpf}\nIdade: {l.Idade}\nContato: {l.Contato}");
        
        if (l.LivrosLeitor.Count > 0)
        {
            Console.WriteLine("Livros que possui:");
            foreach(var livro in l.LivrosLeitor)
            {
                Console.WriteLine($"  - {livro.Titulo} (ISBN: {livro.Isbn})");
            }
        }
        else
        {
            Console.WriteLine("Livros: Nenhum livro cadastrado.");
        }
    }

    static void EditarLeitor()
    {
        Console.Write("Digite o CPF do leitor que deseja editar: ");
        string cpf = Console.ReadLine();
        Leitor l = leitores.Find(x => x.Cpf == cpf);
        
        if (l == null) throw new Exception("Leitor não encontrado.");

        Console.WriteLine("O que deseja editar? 1-Nome, 2-Idade, 3-Contato");
        string op = Console.ReadLine();

        if (op == "1") { Console.Write("Novo Nome: "); l.Nome = Console.ReadLine(); }
        else if (op == "2") { Console.Write("Nova Idade: "); l.Idade = byte.Parse(Console.ReadLine()); }
        else if (op == "3") { Console.Write("Novo Contato: "); l.Contato = Console.ReadLine(); }
        else throw new Exception("Opção inválida.");
        
        Console.WriteLine("Dados atualizados com sucesso!");
    }

    static void ExcluirLeitor()
    {
        Console.Write("Digite o CPF do leitor para excluir: ");
        string cpf = Console.ReadLine();
        Leitor l = leitores.Find(x => x.Cpf == cpf);
        
        if (l != null) 
        { 
            leitores.Remove(l); 
            Console.WriteLine("Leitor removido do sistema."); 
        }
        else 
        {
            throw new Exception("Leitor não encontrado.");
        }
    }

    static void IncluirLivroNoLeitor()
    {
        Console.Write("CPF do Leitor: ");
        Leitor l = leitores.Find(x => x.Cpf == Console.ReadLine());
        if (l == null) throw new Exception("Leitor não existe.");

        Console.WriteLine("\n--- Cadastro de Livro ---");
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine();

        if (l.LivrosLeitor.Exists(b => b.Isbn == isbn))
            throw new Exception("Este leitor já possui um livro com este ISBN.");

        Console.Write("Título: ");
        string titulo = Console.ReadLine();
        Console.Write("Subtítulo (opcional): ");
        string subtitulo = Console.ReadLine();
        Console.Write("Escritor: ");
        string escritor = Console.ReadLine();
        Console.Write("Editora: ");
        string editora = Console.ReadLine();
        Console.Write("Gênero: ");
        string genero = Console.ReadLine();
        Console.Write("Ano de Publicação: ");
        int ano = int.Parse(Console.ReadLine());
        Console.Write("Tipo da Capa: ");
        string capa = Console.ReadLine();
        Console.Write("Número de Páginas: ");
        int paginas = int.Parse(Console.ReadLine());

        Livro novoLivro = new Livro(isbn, titulo, subtitulo, escritor, editora, genero, ano, capa, paginas);
        l.AdicionarLivro(novoLivro); 
        Console.WriteLine("Livro adicionado com sucesso ao leitor!");
    }

    static void EditarLivroNoLeitor()
    {
        Console.Write("CPF do proprietário do livro: ");
        Leitor l = leitores.Find(x => x.Cpf == Console.ReadLine());
        if (l == null) throw new Exception("Leitor não encontrado.");

        Console.Write("ISBN do livro a ser editado: ");
        string isbn = Console.ReadLine();
        Livro liv = l.LivrosLeitor.Find(b => b.Isbn == isbn);

        if (liv == null) throw new Exception("Livro não encontrado com este leitor.");

        Console.WriteLine("O que deseja editar? 1-Título | 2-Escritor | 3-Ano de Publicação | 4-Número de Páginas");
        string op = Console.ReadLine();

        if (op == "1") { Console.Write("Novo Título: "); liv.Titulo = Console.ReadLine(); }
        else if (op == "2") { Console.Write("Novo Escritor: "); liv.Escritor = Console.ReadLine(); }
        else if (op == "3") { Console.Write("Novo Ano: "); liv.AnoPublicacao = int.Parse(Console.ReadLine()); }
        else if (op == "4") { Console.Write("Nova Qtd Páginas: "); liv.NumeroDePaginas = int.Parse(Console.ReadLine()); }
        else throw new Exception("Opção inválida.");

        Console.WriteLine("Livro editado com sucesso!");
    }

    static void DoarLivro()
    {
        Console.Write("Digite o CPF do Doador: ");
        Leitor doador = leitores.Find(x => x.Cpf == Console.ReadLine());
        if (doador == null) throw new Exception("Leitor doador não encontrado.");

        Console.Write("Digite o CPF do Recebedor: ");
        Leitor recebedor = leitores.Find(x => x.Cpf == Console.ReadLine());
        if (recebedor == null) throw new Exception("Leitor recebedor não encontrado.");

        Console.Write("Digite o ISBN do livro a ser doado: ");
        string isbn = Console.ReadLine();
        Livro livroDoado = doador.LivrosLeitor.Find(x => x.Isbn == isbn);

        if (livroDoado == null) throw new Exception("O doador não possui este livro para doar.");

        doador.DoarLivro(recebedor, livroDoado);
        Console.WriteLine("Livro doado com sucesso!");
    }

    static void RemoverLivroDoLeitor()
    {
        Console.Write("CPF do Leitor: ");
        Leitor l = leitores.Find(x => x.Cpf == Console.ReadLine());
        if (l == null) throw new Exception("Leitor não existe.");

        Console.Write("ISBN do livro para remover: ");
        string isbn = Console.ReadLine();
        Livro liv = l.LivrosLeitor.Find(b => b.Isbn == isbn);
        
        if (liv != null) 
        { 
            l.RemoverLivro(liv); 
            Console.WriteLine("Livro removido com sucesso."); 
        }
        else
        {
            throw new Exception("Este livro não pertence a este leitor.");
        }
    }

    static void ProcurarLivro()
    {
        Console.Write("Digite o Título (ou parte dele) do livro que deseja procurar: ");
        string tituloProcurar = Console.ReadLine().ToLower();
        bool encontrou = false;

        Console.WriteLine($"\n--- Resultados para '{tituloProcurar}' ---");
        foreach (var leitor in leitores)
        {
            foreach (var livro in leitor.LivrosLeitor)
            {
                if (livro.Titulo.ToLower().Contains(tituloProcurar))
                {
                    Console.WriteLine($"- O leitor {leitor.Nome} (CPF: {leitor.Cpf}) possui o livro: {livro.Titulo} (ISBN: {livro.Isbn})");
                    encontrou = true;
                }
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Nenhum livro com esse título foi encontrado com os leitores.");
        }
    }
}