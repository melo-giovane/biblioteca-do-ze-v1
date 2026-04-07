namespace Biblioteca;

public class Leitor
{
    public static List<Leitor> leitores = new List<Leitor>();

    public string cpf
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Length == 11)
            {
                if (leitores.Any(leitor => leitor.cpf == value))
                {
                    throw new Exception("CPF já cadastrado! Por favor, insira um CPF diferente.");
                }
                field = value;
            }
        }
    } = string.Empty;

    public string nome
    {
        get;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                field = value;
            }
        }
    } = string.Empty;

    public byte idade
    {
        get;
        set
        {
            if (value > 0)
            {
                field = value;
            }
        }
    } = 0;

    public string contato
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Length == 13)
            {
                field = value;
            }
        }
    } = string.Empty;

    public List<Livro> LivrosLeitor { get; set; } = new List<Livro>();

    public void AdiconarLivro(Livro livro)
    {
        this.LivrosLeitor.Add(livro);
    }
    public void RemoverLivro(Livro livro)
    {
        this.LivrosLeitor.Remove(livro);
    }
    public void DoarLivro(List<Leitor> leitores, string cpfRecebedor, string tituloLivro)
    {
        Leitor? recebedor = leitores.Find(x => x.cpf == cpfRecebedor);
        Livro? livroDoado = this.LivrosLeitor.Find(x => x.Titulo == tituloLivro);

        if (recebedor! != null && livroDoado! != null)
        {
            this.RemoverLivro(livroDoado);
            recebedor.AdiconarLivro(livroDoado);
        }
    }

    public Leitor(string cpf, string nome, byte idade, string contato)
    {
        this.cpf = cpf;
        this.nome = nome;
        this.idade = idade;
        this.contato = contato;
    }
    public Leitor()
    {
    }

    public Leitor CadastroLeitor(string cpf, string nome, byte idade, string contato)
    {
        return new Leitor(cpf, nome, idade, contato);
    }

    public static string ListarLeitores(List<Leitor> listaDeLeitores)
    {
        if (listaDeLeitores.Count == 0)
        {
            return "\nNenhum leitor cadastrado.";
        }

        string resultado = "\n-- Todos os leitores cadastrados --";
        foreach (var leitor in listaDeLeitores)
        {
            resultado += "\n" + leitor.ExibirDetalhes();
        }
        return resultado;
    }

    public string ExibirDetalhes()
    {
        string detalhes = "----------------------------------\n";
        detalhes += $"Nome: {this.nome}\n";
        detalhes += $"CPF: {this.cpf} || Idade: {this.idade}\n";
        detalhes += $"Contato: {this.contato}\n";
        if (LivrosLeitor.Count > 0)
        {
            detalhes += $"Livros: {string.Join(", ", LivrosLeitor.Select(l => l.Titulo))}";
        }
        else
        {
            detalhes += "Livros: Nenhum livro.";
        }
        return detalhes;
    }

    public string editarLeitor(byte opcao, string novoValor)
    {
        switch (opcao)
        {
            case 1:
                this.nome = novoValor;
                return "Nome editado com sucesso!";

            case 2:
                byte.TryParse(novoValor, out byte idadeNova);
                this.idade = idadeNova;
                return "Idade editada com sucesso!";

            case 3:
                this.contato = novoValor;
                return "Contato editado com sucesso!";

            default:
                return "Opção inválida.";
        }
    }
}