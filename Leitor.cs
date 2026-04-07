namespace Biblioteca;

public class Leitor
{
    // Backing fields (campos de suporte privados)
    private string _cpf;
    private string _nome;
    private byte _idade;

    // Propriedades com validação
    public string Cpf
    {
        get => _cpf;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length != 11)
                throw new Exception("O CPF deve conter exatamente 11 dígitos.");
            _cpf = value.Trim();
        }
    }

    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("O nome do leitor não pode estar vazio.");
            _nome = value.Trim();
        }
    }

    public byte Idade
    {
        get => _idade;
        set
        {
            if (value <= 0)
                throw new Exception("A idade deve ser um valor positivo.");
            _idade = value;
        }
    }

    public string Contato { get; set; }

    public List<Livro> LivrosLeitor { get; private set; } = new List<Livro>();

    // Construtores
    public Leitor(string cpf, string nome, byte idade, string contato)
    {
        this.Cpf = cpf;
        this.Nome = nome;
        this.Idade = idade;
        this.Contato = contato;
    }

    public Leitor() { }

    public void AdicionarLivro(Livro livro)
    {
        if (livro == null)
            throw new Exception("Não é possível adicionar um livro nulo.");
        
        this.LivrosLeitor.Add(livro);
    }

    public void RemoverLivro(Livro livro)
    {
        if (!this.LivrosLeitor.Contains(livro))
            throw new Exception("O livro informado não pertence a este leitor.");

        this.LivrosLeitor.Remove(livro);
    }

    public void DoarLivro(Leitor recebedor, Livro livroDoado)
    {
        if (recebedor == null)
            throw new Exception("O leitor recebedor não foi encontrado.");

        if (livroDoado == null || !this.LivrosLeitor.Contains(livroDoado))
            throw new Exception("O leitor doador não possui este livro para doar.");

        this.RemoverLivro(livroDoado);
        recebedor.AdicionarLivro(livroDoado);
    }
}