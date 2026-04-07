namespace Biblioteca;
public class Livro
{
    public string Isbn
    {
        get;
        init
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public string Titulo
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public string SubTitulo
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public string Escritor
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public string Editora
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public string Genero
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public int AnoPublicacao
    {
        get;
        set
        {
            if (value >= 1970 && value <= DateTime.Now.Year)
                field = value;
        }
    } = 0;

    public string TipoDaCapa
    {
        get;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                field = value.Trim();
            }
        }
    } = string.Empty;

    public int NumeroDePaginas
    {
        get;
        set
        {
            if (value > 0)
                field = value;
        }
    } = 0;

    public Livro()
    {
    }

    public Livro(string isbn, string titulo, string subTitulo, string escritor, string editora, string genero, int anoPublicacao, string tipoDaCapa, int numeroDePaginas)
    {
        Isbn = isbn;
        Titulo = titulo;
        SubTitulo = subTitulo;
        Escritor = escritor;
        Editora = editora;
        Genero = genero;
        AnoPublicacao = anoPublicacao;
        TipoDaCapa = tipoDaCapa;
        NumeroDePaginas = numeroDePaginas;
    }

    public Livro CadastroLivro(string isbn, string titulo, string subTitulo, string escritor, string editora, string genero, int anoPublicacao, string tipoDaCapa, int numeroDePaginas)
    {
        return new Livro(isbn, titulo, subTitulo, escritor, editora, genero, anoPublicacao, tipoDaCapa, numeroDePaginas);
    }

    public string editarLivro(int opcao, string novoValor)
    {
        switch (opcao)
        {
            case 1:
                this.Titulo = novoValor;
                break;
            case 2:
                this.SubTitulo = novoValor;
                break;
            case 3:
                this.Escritor = novoValor;
                break;
            case 4:
                this.Editora = novoValor;
                break;
            case 5:
                this.Genero = novoValor;
                break;
            case 6:
                int.TryParse(novoValor, out int ano);
                this.AnoPublicacao = ano;
                break;
            case 7:
                this.TipoDaCapa = novoValor;
                break;
            case 8:
                int.TryParse(novoValor, out int paginas);
                this.NumeroDePaginas = paginas;
                break;
            default:
                return "Opção inválida.";
        }
        return "";
    }
}