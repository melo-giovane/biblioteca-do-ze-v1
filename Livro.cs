namespace Biblioteca;

public class Livro
{
    private string _isbn;
    private string _titulo;
    private string _subTitulo;
    private string _escritor;
    private string _editora;
    private string _genero;
    private int _anoPublicacao;
    private string _tipoDaCapa;
    private int _numeroDePaginas;

    public string Isbn
    {
        get => _isbn;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 10)
                throw new Exception("ISBN inválido. Deve conter ao menos 10 ou 13 caracteres.");
            _isbn = value.Trim();
        }
    }

    public string Titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("O título não pode ser vazio.");
            _titulo = value.Trim();
        }
    }

    public string SubTitulo
    {
        get => _subTitulo;
        set
        {
            _subTitulo = string.IsNullOrWhiteSpace(value) ? "" : value.Trim();
        }
    }

    public string Escritor
    {
        get => _escritor;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("O escritor não pode ser vazio.");
            _escritor = value.Trim();
        }
    }

    public string Editora
    {
        get => _editora;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("A editora não pode ser vazia.");
            _editora = value.Trim();
        }
    }

    public string Genero
    {
        get => _genero;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("O gênero não pode ser vazio.");
            _genero = value.Trim();
        }
    }

    public int AnoPublicacao
    {
        get => _anoPublicacao;
        set
        {
            if (value <= 1970 || value > DateTime.Now.Year)
                throw new Exception("Ano de publicação inválido.");
            _anoPublicacao = value;
        }
    }

    public string TipoDaCapa
    {
        get => _tipoDaCapa;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("O tipo da capa não pode ser vazio.");
            _tipoDaCapa = value.Trim();
        }
    }

    public int NumeroDePaginas
    {
        get => _numeroDePaginas;
        set
        {
            if (value <= 0)
                throw new Exception("O número de páginas deve ser maior que zero.");
            _numeroDePaginas = value;
        }
    }

    public Livro(string isbn, string titulo, string subTitulo, string escritor, string editora, string genero, int ano, string capa, int paginas)
    {
        this.Isbn = isbn;
        this.Titulo = titulo;
        this.SubTitulo = subTitulo;
        this.Escritor = escritor;
        this.Editora = editora;
        this.Genero = genero;
        this.AnoPublicacao = ano;
        this.TipoDaCapa = capa;
        this.NumeroDePaginas = paginas;
    }

    public Livro() 
    { 
        _isbn = "";
        _titulo = "";
        _subTitulo = "";
        _escritor = "";
        _editora = "";
        _genero = "";
        _tipoDaCapa = "";
    }
}